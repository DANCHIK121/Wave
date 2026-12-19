using System;
using System.Buffers.Binary;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Wave.Code.Crypto
{
    /// <summary>
    /// Переиспользуемый AES-256-CTR дешифратор для одного трека (без пересоздания Aes на каждый чанк).
    /// </summary>
    internal sealed class WaveCtrDecryptor : IDisposable
    {
        private readonly Aes _aes;
        private readonly ICryptoTransform _encryptor;
        private readonly ulong _baseCounter;
        private readonly byte[] _counterBlock = new byte[16];
        private readonly byte[] _keystream = new byte[16];
        private long _currentBlock = long.MinValue;
        private bool _disposed;

        public WaveCtrDecryptor(byte[] encKey, byte[] nonce16)
        {
            if (encKey.Length != 32)
            {
                throw new CryptographicException($"Invalid AES key length: {encKey.Length}");
            }
            if (nonce16.Length != 16)
            {
                throw new CryptographicException($"Invalid nonce length: {nonce16.Length}");
            }

            _baseCounter = BinaryPrimitives.ReadUInt64BigEndian(nonce16.AsSpan(8, 8));
            Buffer.BlockCopy(nonce16, 0, _counterBlock, 0, 8);

            _aes = Aes.Create();
            _aes.KeySize = 256;
            _aes.Mode = CipherMode.ECB;
            _aes.Padding = PaddingMode.None;
            _aes.Key = encKey;
            _encryptor = _aes.CreateEncryptor();
        }

        public void DecryptInPlace(long fileOffset, byte[] buffer, int offset, int count)
        {
            if (_disposed || count <= 0) return;
            if (fileOffset < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fileOffset));
            }

            int pos = 0;
            while (pos < count)
            {
                long absOffset = fileOffset + pos;
                long blockIndex = absOffset >> 4;
                int inBlock = (int)(absOffset & 0x0F);

                if (blockIndex != _currentBlock)
                {
                    _currentBlock = blockIndex;
                    ulong ctr = unchecked(_baseCounter + (ulong)blockIndex);
                    BinaryPrimitives.WriteUInt64BigEndian(_counterBlock.AsSpan(8, 8), ctr);
                    _encryptor.TransformBlock(_counterBlock, 0, 16, _keystream, 0);
                }

                int take = Math.Min(16 - inBlock, count - pos);
                int dst = offset + pos;
                for (int i = 0; i < take; i++)
                {
                    buffer[dst + i] ^= _keystream[inBlock + i];
                }
                pos += take;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            try { _encryptor.Dispose(); } catch { }
            try { _aes.Dispose(); } catch { }
        }
    }

    internal sealed class WaveCryptoSession
    {
        public string SessionId { get; }
        public string ServerBaseUrl { get; }
        public string DeviceId { get; }
        public string Cipher { get; }
        public byte[] EncKey { get; }
        public DateTimeOffset ExpiresAtUtc { get; }

        public WaveCryptoSession(
            string sessionId,
            string serverBaseUrl,
            string deviceId,
            string cipher,
            byte[] encKey,
            DateTimeOffset expiresAtUtc)
        {
            SessionId = sessionId;
            ServerBaseUrl = serverBaseUrl;
            DeviceId = deviceId;
            Cipher = cipher;
            EncKey = encKey;
            ExpiresAtUtc = expiresAtUtc;
        }

        public bool IsValidFor(string serverBaseUrl, string deviceId)
        {
            return !string.IsNullOrEmpty(SessionId)
                && EncKey.Length == 32
                && string.Equals(ServerBaseUrl, serverBaseUrl, StringComparison.OrdinalIgnoreCase)
                && string.Equals(DeviceId, deviceId, StringComparison.Ordinal)
                && DateTimeOffset.UtcNow < ExpiresAtUtc.AddSeconds(-30);
        }

        public WaveCtrDecryptor CreateDecryptor(byte[] nonce16) => new(EncKey, nonce16);

        public void DecryptInPlace(byte[] nonce16, long fileOffset, byte[] buffer, int offset, int count)
        {
            if (count <= 0) return;
            using var decryptor = CreateDecryptor(nonce16);
            decryptor.DecryptInPlace(fileOffset, buffer, offset, count);
        }
    }

    internal static class WaveStreamCrypto
    {
        public const string HeaderDeviceId = "X-Wave-Device-Id";
        public const string HeaderSession = "X-Wave-Session";
        public const string HeaderToken = "X-Wave-Token";
        public const string HeaderEncrypted = "X-Wave-Encrypted";
        public const string HeaderNonce = "X-Wave-Nonce";
        public const string HeaderTotalSize = "X-Wave-Total-Size";
        public const string SupportedCipher = "aes-256-ctr-v1";

        private static readonly byte[] HkdfInfo = BuildHkdfInfo("wave-stream-aes-key-v1");
        private static readonly SemaphoreSlim HandshakeLock = new(1, 1);

        private static WaveCryptoSession? _current;

        public static WaveCryptoSession? CurrentSession => Volatile.Read(ref _current);

        public static bool HasActiveSession(string serverBaseUrl, string deviceId)
        {
            var s = Volatile.Read(ref _current);
            return s != null && s.IsValidFor(NormalizeBaseUrl(serverBaseUrl), deviceId);
        }

        public static void ClearSession()
        {
            Volatile.Write(ref _current, null);
        }

        public static string NormalizeBaseUrl(string url)
        {
            return (url ?? "").Trim().TrimEnd('/');
        }

        public static void AttachClientHeaders(
            HttpRequestMessage request,
            string deviceId,
            string? streamToken,
            string? sessionId = null)
        {
            if (!string.IsNullOrWhiteSpace(deviceId))
            {
                request.Headers.Remove(HeaderDeviceId);
                request.Headers.TryAddWithoutValidation(HeaderDeviceId, deviceId);
            }

            if (!string.IsNullOrWhiteSpace(streamToken))
            {
                request.Headers.Remove(HeaderToken);
                request.Headers.TryAddWithoutValidation(HeaderToken, streamToken.Trim());
            }

            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                request.Headers.Remove(HeaderSession);
                request.Headers.TryAddWithoutValidation(HeaderSession, sessionId);
            }
        }

        public static async Task<WaveCryptoSession> EnsureSessionAsync(
            HttpClient httpClient,
            string serverBaseUrl,
            string deviceId,
            string? streamToken,
            bool forceRefresh = false,
            CancellationToken cancellationToken = default)
        {
            string baseUrl = NormalizeBaseUrl(serverBaseUrl);
            if (!forceRefresh)
            {
                var cached = Volatile.Read(ref _current);
                if (cached != null && cached.IsValidFor(baseUrl, deviceId))
                {
                    return cached;
                }
            }

            await HandshakeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (!forceRefresh)
                {
                    var cached = Volatile.Read(ref _current);
                    if (cached != null && cached.IsValidFor(baseUrl, deviceId))
                    {
                        return cached;
                    }
                }

                using var ecdh = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
                byte[] clientPubSec1 = ExportUncompressedSec1(ecdh.ExportParameters(false));
                string json = BuildHandshakeRequestJson(
                    Convert.ToBase64String(clientPubSec1),
                    deviceId,
                    string.IsNullOrWhiteSpace(streamToken) ? null : streamToken.Trim());

                using var req = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/crypto/handshake")
                {
                    Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                };
                AttachClientHeaders(req, deviceId, streamToken);

                using var resp = await httpClient.SendAsync(req, cancellationToken).ConfigureAwait(false);
                string body = await resp.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                string contentType = resp.Content.Headers.ContentType?.MediaType ?? "";

                if (!resp.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Handshake HTTP {(int)resp.StatusCode}: {Shorten(body, 140)}");
                }

                JsonDocument doc;
                try
                {
                    doc = JsonDocument.Parse(body);
                }
                catch (JsonException jex)
                {
                    throw new CryptographicException(
                        $"Не-JSON ответ ({contentType}, HTTP {(int)resp.StatusCode}): {Shorten(body, 120)}",
                        jex);
                }

                using (doc)
                {
                    var root = doc.RootElement;
                    if (root.ValueKind != JsonValueKind.Object)
                    {
                        throw new CryptographicException($"Ожидался JSON-объект, получено: {Shorten(body, 120)}");
                    }

                    string sessionId = ReadString(root, "sessionId", "session_id");
                    string serverPubB64 = ReadString(root, "serverPublicKey", "server_public_key");
                    string saltB64 = ReadString(root, "salt", "hkdfSalt", "hkdf_salt");
                    string cipher = ReadString(root, "cipher");
                    long expiresIn = ReadLong(root, 3600, "expiresInSecs", "expires_in_secs", "expiresIn", "expires_in");

                    if (string.IsNullOrWhiteSpace(sessionId)
                        || string.IsNullOrWhiteSpace(serverPubB64)
                        || string.IsNullOrWhiteSpace(saltB64))
                    {
                        throw new CryptographicException($"Неполный ответ handshake: {Shorten(body, 140)}");
                    }

                    byte[] serverPubBytes = Convert.FromBase64String(serverPubB64);
                    byte[] salt = Convert.FromBase64String(saltB64);

                    using var serverEcdh = ECDiffieHellman.Create();
                    serverEcdh.ImportParameters(ImportUncompressedSec1(serverPubBytes));
                    byte[] sharedSecret = ecdh.DeriveRawSecretAgreement(serverEcdh.PublicKey);
                    byte[] encKey = DeriveHkdfSha256Key(salt, sharedSecret);

                    CryptographicOperations.ZeroMemory(sharedSecret);

                    if (expiresIn <= 60) expiresIn = 3600;
                    var session = new WaveCryptoSession(
                        sessionId,
                        baseUrl,
                        deviceId,
                        string.IsNullOrWhiteSpace(cipher) ? SupportedCipher : cipher,
                        encKey,
                        DateTimeOffset.UtcNow.AddSeconds(expiresIn));

                    Volatile.Write(ref _current, session);
                    return session;
                }
            }
            finally
            {
                HandshakeLock.Release();
            }
        }

        private static string BuildHandshakeRequestJson(string clientPubB64, string deviceId, string? authToken)
        {
            using var ms = new MemoryStream();
            using (var writer = new Utf8JsonWriter(ms))
            {
                writer.WriteStartObject();
                writer.WriteString("clientPublicKey", clientPubB64);
                writer.WriteString("deviceId", deviceId ?? "");
                if (!string.IsNullOrWhiteSpace(authToken))
                {
                    writer.WriteString("authToken", authToken);
                }
                else
                {
                    writer.WriteNull("authToken");
                }
                writer.WriteEndObject();
            }
            return System.Text.Encoding.UTF8.GetString(ms.ToArray());
        }

        private static string ReadString(JsonElement obj, params string[] names)
        {
            foreach (var name in names)
            {
                if (obj.TryGetProperty(name, out var val) && val.ValueKind == JsonValueKind.String)
                {
                    return val.GetString() ?? "";
                }
            }
            return "";
        }

        private static long ReadLong(JsonElement obj, long fallback, params string[] names)
        {
            foreach (var name in names)
            {
                if (!obj.TryGetProperty(name, out var val)) continue;
                if (val.ValueKind == JsonValueKind.Number)
                {
                    if (val.TryGetInt64(out long l)) return l;
                    if (val.TryGetDouble(out double d)) return (long)d;
                }
                else if (val.ValueKind == JsonValueKind.String && long.TryParse(val.GetString(), out long s))
                {
                    return s;
                }
            }
            return fallback;
        }

        private static string Shorten(string s, int maxLen)
        {
            if (string.IsNullOrEmpty(s)) return "<пусто>";
            string clean = s.Replace('\r', ' ').Replace('\n', ' ').Trim();
            return clean.Length <= maxLen ? clean : clean.Substring(0, maxLen) + "...";
        }

        private static byte[] BuildHkdfInfo(string label)
        {
            byte[] labelBytes = System.Text.Encoding.ASCII.GetBytes(label);
            byte[] info = new byte[labelBytes.Length + 1];
            Buffer.BlockCopy(labelBytes, 0, info, 0, labelBytes.Length);
            info[labelBytes.Length] = 0x01;
            return info;
        }

        private static byte[] DeriveHkdfSha256Key(byte[] salt, byte[] ikm)
        {
            byte[] prk;
            using (var hmacExtract = new HMACSHA256(salt))
            {
                prk = hmacExtract.ComputeHash(ikm);
            }

            try
            {
                using var hmacExpand = new HMACSHA256(prk);
                return hmacExpand.ComputeHash(HkdfInfo);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(prk);
            }
        }

        private static byte[] ExportUncompressedSec1(ECParameters p)
        {
            if (p.Q.X == null || p.Q.Y == null)
            {
                throw new CryptographicException("Invalid P-256 public key parameters.");
            }

            byte[] sec1 = new byte[65];
            sec1[0] = 0x04;
            WritePadded32(p.Q.X, sec1, 1);
            WritePadded32(p.Q.Y, sec1, 33);
            return sec1;
        }

        private static void WritePadded32(byte[] src, byte[] dst, int dstOffset)
        {
            if (src.Length > 32)
            {
                Buffer.BlockCopy(src, src.Length - 32, dst, dstOffset, 32);
            }
            else
            {
                Buffer.BlockCopy(src, 0, dst, dstOffset + (32 - src.Length), src.Length);
            }
        }

        private static ECParameters ImportUncompressedSec1(byte[] sec1)
        {
            if (sec1.Length != 65 || sec1[0] != 0x04)
            {
                throw new CryptographicException("Server public key must be 65-byte uncompressed SEC1 P-256 point.");
            }

            byte[] x = new byte[32];
            byte[] y = new byte[32];
            Buffer.BlockCopy(sec1, 1, x, 0, 32);
            Buffer.BlockCopy(sec1, 33, y, 0, 32);

            return new ECParameters
            {
                Curve = ECCurve.NamedCurves.nistP256,
                Q = new ECPoint
                {
                    X = x,
                    Y = y
                }
            };
        }

        public static string? TryGetHeaderValue(HttpResponseHeaders headers, string name)
        {
            if (headers.TryGetValues(name, out var values))
            {
                foreach (var v in values)
                {
                    if (!string.IsNullOrWhiteSpace(v)) return v.Trim();
                }
            }
            return null;
        }
    }
}