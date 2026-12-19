using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Stream = System.IO.Stream;
using Android.Media;

namespace Wave.Code.Crypto
{
    /// <summary>
    /// Непрерывный фоновый загрузчик зашифрованного аудиопотока с мгновенным стартом,
    /// RAM-кэшем (до 32 МБ на трек), автовозобновлением при обрыве и поддержкой перемотки/ID3-проб.
    /// </summary>
    internal sealed class EncryptedStreamDataSource : MediaDataSource
    {
        private const int ChunkSize = 256 * 1024;            // 256 КБ на блок кэша
        private const int MaxCachedChunks = 128;             // до 32 МБ (полный трек целиком в памяти)
        private const int InitialReadyBytes = 128 * 1024;    // старт воспроизведения после первых 128 КБ
        private const int NetReadBufferSize = 64 * 1024;     // 64 КБ за один вызов чтения из сокета
        private const int WaitAheadDistanceBytes = 1024 * 1024;
        private const int MaxBgRetries = 3;
        private const int MaxWaitForStreamMs = 15_000;

        private sealed class ChunkEntry
        {
            public readonly byte[] Data;
            public int Filled;
            public bool Complete;

            public ChunkEntry(int capacity)
            {
                Data = new byte[capacity];
            }
        }

        private readonly HttpClient _httpClient;
        private readonly string _serverBaseUrl;
        private readonly string _streamUrl;
        private readonly string _deviceId;
        private readonly string? _streamToken;

        private readonly object _lock = new();
        private readonly Dictionary<long, ChunkEntry> _chunks = new();
        private readonly LinkedList<long> _lru = new();
        private readonly CancellationTokenSource _closeCts = new();

        private WaveCryptoSession _session;
        private byte[]? _nonce16;
        private bool _isEncrypted;
        private long _totalSize = -1;
        private long _bgCursor;
        private bool _bgRunning;
        private bool _bgCompleted;
        private volatile bool _closed;
        private int _activeReads;

        public bool IsEncrypted => _isEncrypted;

        private EncryptedStreamDataSource(
            HttpClient httpClient,
            string serverBaseUrl,
            string streamUrl,
            string deviceId,
            string? streamToken,
            WaveCryptoSession session,
            byte[]? nonce16,
            bool isEncrypted,
            long totalSize)
        {
            _httpClient = httpClient;
            _serverBaseUrl = serverBaseUrl;
            _streamUrl = streamUrl;
            _deviceId = deviceId;
            _streamToken = streamToken;
            _session = session;
            _nonce16 = nonce16;
            _isEncrypted = isEncrypted;
            _totalSize = totalSize;
        }

        public static async Task<EncryptedStreamDataSource> OpenAsync(
            HttpClient httpClient,
            string serverBaseUrl,
            string streamUrl,
            string deviceId,
            string? streamToken,
            CancellationToken cancellationToken = default)
        {
            string baseUrl = WaveStreamCrypto.NormalizeBaseUrl(serverBaseUrl);
            string fullUrl = ResolveUrl(baseUrl, streamUrl);

            WaveCryptoSession session = await WaveStreamCrypto.EnsureSessionAsync(
                httpClient,
                baseUrl,
                deviceId,
                streamToken,
                forceRefresh: false,
                cancellationToken).ConfigureAwait(false);

            for (int attempt = 0; attempt < 2; attempt++)
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, fullUrl);
                WaveStreamCrypto.AttachClientHeaders(req, deviceId, streamToken, session.SessionId);

                HttpResponseMessage? resp = await httpClient
                    .SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                    .ConfigureAwait(false);

                if ((resp.StatusCode == HttpStatusCode.Unauthorized || resp.StatusCode == HttpStatusCode.Forbidden)
                    && attempt == 0)
                {
                    resp.Dispose();
                    session = await WaveStreamCrypto.EnsureSessionAsync(
                        httpClient,
                        baseUrl,
                        deviceId,
                        streamToken,
                        forceRefresh: true,
                        cancellationToken).ConfigureAwait(false);
                    continue;
                }

                if (resp.StatusCode != HttpStatusCode.OK && resp.StatusCode != HttpStatusCode.PartialContent)
                {
                    int code = (int)resp.StatusCode;
                    resp.Dispose();
                    throw new HttpRequestException($"Stream open failed ({code})");
                }

                try
                {
                    long totalSize = ParseTotalSize(resp);
                    string? encHeader = WaveStreamCrypto.TryGetHeaderValue(resp.Headers, WaveStreamCrypto.HeaderEncrypted);
                    string? nonceHeader = WaveStreamCrypto.TryGetHeaderValue(resp.Headers, WaveStreamCrypto.HeaderNonce);

                    bool isEncrypted = !string.IsNullOrEmpty(encHeader)
                        && encHeader.Equals(WaveStreamCrypto.SupportedCipher, StringComparison.OrdinalIgnoreCase);

                    byte[]? nonce16 = null;
                    if (isEncrypted)
                    {
                        if (string.IsNullOrEmpty(nonceHeader))
                        {
                            throw new InvalidOperationException("Encrypted stream is missing nonce header.");
                        }
                        nonce16 = Convert.FromBase64String(nonceHeader);
                        if (nonce16.Length != 16)
                        {
                            throw new InvalidOperationException("Encrypted stream nonce must be 16 bytes.");
                        }
                    }

                    var ds = new EncryptedStreamDataSource(
                        httpClient,
                        baseUrl,
                        fullUrl,
                        deviceId,
                        streamToken,
                        session,
                        nonce16,
                        isEncrypted,
                        totalSize);

                    Stream netStream = await resp.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                    WaveCtrDecryptor? decryptor = (isEncrypted && nonce16 != null)
                        ? session.CreateDecryptor(nonce16)
                        : null;

                    byte[] readBuf = new byte[NetReadBufferSize];
                    long cursor = 0;
                    bool eof = false;

                    // Читаем стартовую порцию синхронно для мгновенного запуска MediaPlayer
                    while (cursor < InitialReadyBytes)
                    {
                        int n = await netStream.ReadAsync(readBuf, 0, readBuf.Length, cancellationToken)
                            .ConfigureAwait(false);
                        if (n <= 0)
                        {
                            eof = true;
                            break;
                        }
                        decryptor?.DecryptInPlace(cursor, readBuf, 0, n);
                        ds.AppendSequentialBytes(cursor, readBuf, n);
                        cursor += n;
                    }

                    if (eof)
                    {
                        decryptor?.Dispose();
                        netStream.Dispose();
                        resp.Dispose();
                        ds.MarkBackgroundFinished(cursor, reachedEof: true);
                    }
                    else
                    {
                        // Продолжаем скачивать весь остальной трек в фоне через это же соединение
                        ds._bgCursor = cursor;
                        ds._bgRunning = true;
                        var ownedResp = resp;
                        var ownedStream = netStream;
                        var ownedDecryptor = decryptor;
                        resp = null;

                        _ = Task.Run(() => ds.BackgroundDownloadLoopAsync(
                            ownedResp,
                            ownedStream,
                            ownedDecryptor,
                            cursor,
                            readBuf));
                    }

                    return ds;
                }
                catch
                {
                    resp?.Dispose();
                    throw;
                }
            }

            throw new HttpRequestException("Unable to open encrypted stream after re-handshake.");
        }

        private async Task BackgroundDownloadLoopAsync(
            HttpResponseMessage? initialResp,
            Stream? initialStream,
            WaveCtrDecryptor? decryptor,
            long cursor,
            byte[] readBuf)
        {
            HttpResponseMessage? resp = initialResp;
            Stream? netStream = initialStream;
            WaveCtrDecryptor? activeDecryptor = decryptor;
            CancellationToken ct;
            try { ct = _closeCts.Token; }
            catch
            {
                try { activeDecryptor?.Dispose(); } catch { }
                try { netStream?.Dispose(); } catch { }
                try { resp?.Dispose(); } catch { }
                MarkBackgroundFinished(cursor, reachedEof: false);
                return;
            }

            int retries = 0;
            bool reachedEof = false;

            try
            {
                while (!_closed && !ct.IsCancellationRequested)
                {
                    if (netStream == null)
                    {
                        if (retries >= MaxBgRetries) break;
                        retries++;
                        try { await Task.Delay(250 * retries, ct).ConfigureAwait(false); }
                        catch (System.OperationCanceledException) { break; }

                        var reopened = await ReopenFromOffsetAsync(cursor, ct).ConfigureAwait(false);
                        if (reopened == null) continue;

                        resp = reopened.Value.Response;
                        netStream = reopened.Value.Stream;
                        if (reopened.Value.NewDecryptor != null)
                        {
                            try { activeDecryptor?.Dispose(); } catch { }
                            activeDecryptor = reopened.Value.NewDecryptor;
                        }
                    }

                    try
                    {
                        int n = await netStream.ReadAsync(readBuf, 0, readBuf.Length, ct).ConfigureAwait(false);
                        if (n <= 0)
                        {
                            reachedEof = true;
                            break;
                        }

                        activeDecryptor?.DecryptInPlace(cursor, readBuf, 0, n);
                        AppendSequentialBytes(cursor, readBuf, n);
                        cursor += n;
                        retries = 0;

                        if (_totalSize > 0 && cursor >= _totalSize)
                        {
                            reachedEof = true;
                            break;
                        }
                    }
                    catch (System.OperationCanceledException)
                    {
                        break;
                    }
                    catch
                    {
                        try { netStream?.Dispose(); } catch { }
                        try { resp?.Dispose(); } catch { }
                        netStream = null;
                        resp = null;
                    }
                }
            }
            finally
            {
                try { activeDecryptor?.Dispose(); } catch { }
                try { netStream?.Dispose(); } catch { }
                try { resp?.Dispose(); } catch { }
                MarkBackgroundFinished(cursor, reachedEof);
            }
        }

        private async Task<(HttpResponseMessage Response, Stream Stream, WaveCtrDecryptor? NewDecryptor)?> ReopenFromOffsetAsync(
            long offset,
            CancellationToken ct)
        {
            for (int attempt = 0; attempt < 2 && !_closed && !ct.IsCancellationRequested; attempt++)
            {
                try
                {
                    using var req = new HttpRequestMessage(HttpMethod.Get, _streamUrl);
                    if (offset > 0)
                    {
                        req.Headers.Range = new RangeHeaderValue(offset, null);
                    }
                    WaveStreamCrypto.AttachClientHeaders(req, _deviceId, _streamToken, _session.SessionId);

                    var resp = await _httpClient
                        .SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct)
                        .ConfigureAwait(false);

                    if ((resp.StatusCode == HttpStatusCode.Unauthorized || resp.StatusCode == HttpStatusCode.Forbidden)
                        && attempt == 0)
                    {
                        resp.Dispose();
                        _session = await WaveStreamCrypto.EnsureSessionAsync(
                            _httpClient,
                            _serverBaseUrl,
                            _deviceId,
                            _streamToken,
                            forceRefresh: true,
                            ct).ConfigureAwait(false);
                        continue;
                    }

                    if (resp.StatusCode != HttpStatusCode.OK && resp.StatusCode != HttpStatusCode.PartialContent)
                    {
                        resp.Dispose();
                        return null;
                    }

                    // Если сервер не поддержал Range и вернул 200 с 0 — не портим смещение
                    if (offset > 0 && resp.StatusCode == HttpStatusCode.OK)
                    {
                        resp.Dispose();
                        return null;
                    }

                    long serverTotal = ParseTotalSize(resp);
                    string? encHeader = WaveStreamCrypto.TryGetHeaderValue(resp.Headers, WaveStreamCrypto.HeaderEncrypted);
                    string? nonceHeader = WaveStreamCrypto.TryGetHeaderValue(resp.Headers, WaveStreamCrypto.HeaderNonce);
                    bool encrypted = !string.IsNullOrEmpty(encHeader)
                        && encHeader.Equals(WaveStreamCrypto.SupportedCipher, StringComparison.OrdinalIgnoreCase);

                    WaveCtrDecryptor? newDecryptor = null;
                    if (encrypted)
                    {
                        byte[] nonce = !string.IsNullOrEmpty(nonceHeader)
                            ? Convert.FromBase64String(nonceHeader)
                            : (_nonce16 ?? throw new InvalidOperationException("Missing stream nonce."));
                        lock (_lock)
                        {
                            _nonce16 = nonce;
                            _isEncrypted = true;
                        }
                        newDecryptor = _session.CreateDecryptor(nonce);
                    }

                    if (serverTotal > 0)
                    {
                        lock (_lock)
                        {
                            if (_totalSize < 0) _totalSize = serverTotal;
                        }
                    }

                    var stream = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                    return (resp, stream, newDecryptor);
                }
                catch (System.OperationCanceledException)
                {
                    return null;
                }
                catch
                {
                    if (attempt == 1) return null;
                }
            }
            return null;
        }

        private void AppendSequentialBytes(long fileOffset, byte[] src, int count)
        {
            if (_closed || count <= 0) return;

            lock (_lock)
            {
                if (_closed) return;

                int srcPos = 0;
                while (srcPos < count)
                {
                    long absPos = fileOffset + srcPos;
                    long chunkIndex = absPos / ChunkSize;
                    int inChunk = (int)(absPos % ChunkSize);
                    int expectedCap = GetExpectedChunkSize(chunkIndex);

                    if (!_chunks.TryGetValue(chunkIndex, out var entry))
                    {
                        entry = new ChunkEntry(expectedCap);
                        _chunks[chunkIndex] = entry;
                        _lru.AddFirst(chunkIndex);
                        EvictIfNeededLocked(protectIndex: chunkIndex);
                    }
                    else
                    {
                        _lru.Remove(chunkIndex);
                        _lru.AddFirst(chunkIndex);
                    }

                    int take = Math.Min(count - srcPos, entry.Data.Length - inChunk);
                    if (!entry.Complete && take > 0)
                    {
                        Buffer.BlockCopy(src, srcPos, entry.Data, inChunk, take);
                        int endPos = inChunk + take;
                        if (endPos > entry.Filled)
                        {
                            entry.Filled = endPos;
                        }
                        if (entry.Filled >= expectedCap && _totalSize > 0)
                        {
                            entry.Complete = true;
                        }
                    }

                    srcPos += Math.Max(take, 1);
                }

                long newCursor = fileOffset + count;
                if (newCursor > _bgCursor)
                {
                    _bgCursor = newCursor;
                }
                Monitor.PulseAll(_lock);
            }
        }

        private void MarkBackgroundFinished(long finalCursor, bool reachedEof)
        {
            lock (_lock)
            {
                if (finalCursor > _bgCursor)
                {
                    _bgCursor = finalCursor;
                }
                if (reachedEof)
                {
                    if (_totalSize < 0) _totalSize = _bgCursor;
                    _bgCompleted = true;
                }
                _bgRunning = false;
                Monitor.PulseAll(_lock);
            }
        }

        private int GetExpectedChunkSize(long chunkIndex)
        {
            if (_totalSize > 0)
            {
                long start = chunkIndex * ChunkSize;
                long rem = _totalSize - start;
                if (rem > 0 && rem < ChunkSize)
                {
                    return (int)rem;
                }
            }
            return ChunkSize;
        }

        private void EvictIfNeededLocked(long protectIndex)
        {
            while (_lru.Count > MaxCachedChunks && _lru.Last != null)
            {
                var node = _lru.Last;
                if (node.Value == protectIndex && node.Previous != null)
                {
                    node = node.Previous;
                }
                long victim = node.Value;
                _lru.Remove(node);
                _chunks.Remove(victim);
            }
        }

        public override long Size => _closed ? -1 : _totalSize;

        public override int ReadAt(long position, byte[]? buffer, int offset, int size)
        {
            if (_closed || buffer == null || size <= 0) return -1;
            if (position < 0 || offset < 0 || offset > buffer.Length) return -1;
            if (size > buffer.Length - offset) size = buffer.Length - offset;
            if (size <= 0) return -1;

            Interlocked.Increment(ref _activeReads);
            try
            {
                if (_closed) return -1;

                long totalSnapshot;
                lock (_lock) totalSnapshot = _totalSize;
                if (totalSnapshot >= 0 && position >= totalSnapshot) return -1;

                int remaining = size;
                if (totalSnapshot >= 0 && position + remaining > totalSnapshot)
                {
                    remaining = (int)(totalSnapshot - position);
                }

                int totalRead = 0;
                while (remaining > 0 && !_closed)
                {
                    long absPos = position + totalRead;
                    long chunkIndex = absPos / ChunkSize;
                    int inChunk = (int)(absPos % ChunkSize);

                    // 1) Пробуем отдать сразу из RAM-кэша или дождаться фонового потока
                    int copied = TryCopyFromCacheOrWait(chunkIndex, inChunk, buffer, offset + totalRead, remaining);
                    if (copied > 0)
                    {
                        totalRead += copied;
                        remaining -= copied;
                        continue;
                    }

                    // 2) Точечный Range-запрос только для дальнего seek / чтения ID3v1-хвоста без остановки фонового потока
                    if (_closed) break;
                    ChunkEntry? fetched = FetchSingleChunkBlocking(chunkIndex);
                    if (fetched == null || inChunk >= fetched.Filled)
                    {
                        break;
                    }

                    int take = Math.Min(remaining, fetched.Filled - inChunk);
                    Buffer.BlockCopy(fetched.Data, inChunk, buffer, offset + totalRead, take);
                    totalRead += take;
                    remaining -= take;
                }

                return totalRead == 0 ? -1 : totalRead;
            }
            catch
            {
                return -1;
            }
            finally
            {
                Interlocked.Decrement(ref _activeReads);
            }
        }

        private int TryCopyFromCacheOrWait(long chunkIndex, int inChunk, byte[] dst, int dstOffset, int maxBytes)
        {
            long absPos = chunkIndex * ChunkSize + inChunk;
            int waitedMs = 0;

            lock (_lock)
            {
                while (!_closed)
                {
                    if (_chunks.TryGetValue(chunkIndex, out var entry) && inChunk < entry.Filled)
                    {
                        _lru.Remove(chunkIndex);
                        _lru.AddFirst(chunkIndex);
                        int take = Math.Min(maxBytes, entry.Filled - inChunk);
                        Buffer.BlockCopy(entry.Data, inChunk, dst, dstOffset, take);
                        return take;
                    }

                    if (_totalSize >= 0 && absPos >= _totalSize)
                    {
                        return 0;
                    }

                    bool canWaitOnBg = _bgRunning
                        && !_bgCompleted
                        && absPos >= _bgCursor - ChunkSize
                        && absPos <= _bgCursor + WaitAheadDistanceBytes
                        && waitedMs < MaxWaitForStreamMs;

                    if (!canWaitOnBg)
                    {
                        return 0;
                    }

                    Monitor.Wait(_lock, 100);
                    waitedMs += 100;
                }
            }

            return 0;
        }

        private ChunkEntry? FetchSingleChunkBlocking(long chunkIndex)
        {
            CancellationToken ct;
            try { ct = _closeCts.Token; }
            catch { return null; }

            long start = chunkIndex * ChunkSize;
            long totalSnapshot;
            lock (_lock) totalSnapshot = _totalSize;

            if (totalSnapshot >= 0 && start >= totalSnapshot) return null;

            long end = totalSnapshot > 0
                ? Math.Min(totalSnapshot - 1, start + ChunkSize - 1)
                : start + ChunkSize - 1;

            for (int attempt = 0; attempt < 2 && !_closed && !ct.IsCancellationRequested; attempt++)
            {
                try
                {
                    using var req = new HttpRequestMessage(HttpMethod.Get, _streamUrl);
                    req.Headers.Range = new RangeHeaderValue(start, end);
                    WaveStreamCrypto.AttachClientHeaders(req, _deviceId, _streamToken, _session.SessionId);

                    using var resp = _httpClient
                        .SendAsync(req, HttpCompletionOption.ResponseContentRead, ct)
                        .GetAwaiter()
                        .GetResult();

                    if (_closed || ct.IsCancellationRequested) return null;

                    if ((resp.StatusCode == HttpStatusCode.Unauthorized || resp.StatusCode == HttpStatusCode.Forbidden)
                        && attempt == 0)
                    {
                        _session = WaveStreamCrypto.EnsureSessionAsync(
                                _httpClient,
                                _serverBaseUrl,
                                _deviceId,
                                _streamToken,
                                forceRefresh: true,
                                ct)
                            .GetAwaiter()
                            .GetResult();
                        continue;
                    }

                    if (resp.StatusCode != HttpStatusCode.OK && resp.StatusCode != HttpStatusCode.PartialContent)
                    {
                        return null;
                    }

                    long serverTotal = ParseTotalSize(resp);
                    string? encHeader = WaveStreamCrypto.TryGetHeaderValue(resp.Headers, WaveStreamCrypto.HeaderEncrypted);
                    string? nonceHeader = WaveStreamCrypto.TryGetHeaderValue(resp.Headers, WaveStreamCrypto.HeaderNonce);
                    bool encrypted = !string.IsNullOrEmpty(encHeader)
                        && encHeader.Equals(WaveStreamCrypto.SupportedCipher, StringComparison.OrdinalIgnoreCase);

                    byte[] bytes = resp.Content.ReadAsByteArrayAsync(ct).GetAwaiter().GetResult();
                    if (_closed || ct.IsCancellationRequested || bytes.Length == 0) return null;

                    if (resp.StatusCode == HttpStatusCode.OK && start > 0)
                    {
                        if (start >= bytes.Length) return null;
                        int sliceLen = (int)Math.Min(end - start + 1, bytes.Length - start);
                        byte[] slice = new byte[sliceLen];
                        Buffer.BlockCopy(bytes, (int)start, slice, 0, sliceLen);
                        bytes = slice;
                    }

                    if (encrypted)
                    {
                        byte[] nonce = !string.IsNullOrEmpty(nonceHeader)
                            ? Convert.FromBase64String(nonceHeader)
                            : (_nonce16 ?? throw new InvalidOperationException("Missing stream nonce."));
                        lock (_lock)
                        {
                            _nonce16 = nonce;
                            _isEncrypted = true;
                        }
                        _session.DecryptInPlace(nonce, start, bytes, 0, bytes.Length);
                    }

                    var entry = new ChunkEntry(bytes.Length)
                    {
                        Filled = bytes.Length,
                        Complete = true
                    };
                    Buffer.BlockCopy(bytes, 0, entry.Data, 0, bytes.Length);

                    lock (_lock)
                    {
                        if (serverTotal > 0 && _totalSize < 0)
                        {
                            _totalSize = serverTotal;
                        }
                        if (!_closed)
                        {
                            _chunks[chunkIndex] = entry;
                            _lru.Remove(chunkIndex);
                            _lru.AddFirst(chunkIndex);
                            EvictIfNeededLocked(protectIndex: chunkIndex);
                        }
                    }

                    return entry;
                }
                catch (System.OperationCanceledException)
                {
                    return null;
                }
                catch
                {
                    if (attempt == 1 || _closed) return null;
                }
            }

            return null;
        }

        public void RequestClose()
        {
            _closed = true;
            try
            {
                if (!_closeCts.IsCancellationRequested)
                {
                    _closeCts.Cancel();
                }
            }
            catch { }

            lock (_lock)
            {
                Monitor.PulseAll(_lock);
            }
        }

        public void WaitForReadsToFinish(int maxWaitMs = 400)
        {
            int waited = 0;
            while (Volatile.Read(ref _activeReads) > 0 && waited < maxWaitMs)
            {
                Thread.Sleep(10);
                waited += 10;
            }
        }

        public override void Close()
        {
            RequestClose();
            lock (_lock)
            {
                _chunks.Clear();
                _lru.Clear();
                Monitor.PulseAll(_lock);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                RequestClose();
                lock (_lock)
                {
                    _chunks.Clear();
                    _lru.Clear();
                    Monitor.PulseAll(_lock);
                }
                try { _closeCts.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }

        private static long ParseTotalSize(HttpResponseMessage resp)
        {
            string? explicitTotal = WaveStreamCrypto.TryGetHeaderValue(resp.Headers, WaveStreamCrypto.HeaderTotalSize);
            if (!string.IsNullOrEmpty(explicitTotal) && long.TryParse(explicitTotal, out long parsedExplicit) && parsedExplicit >= 0)
            {
                return parsedExplicit;
            }

            if (resp.Content.Headers.ContentRange?.Length is long crLen && crLen >= 0)
            {
                return crLen;
            }

            if (resp.Content.Headers.ContentLength is long clLen && clLen >= 0 && resp.StatusCode == HttpStatusCode.OK)
            {
                return clLen;
            }

            return -1;
        }

        private static string ResolveUrl(string baseUrl, string url)
        {
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return url;
            }
            return url.StartsWith('/') ? baseUrl + url : $"{baseUrl}/{url}";
        }
    }
}