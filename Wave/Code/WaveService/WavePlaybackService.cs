using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Android.OS;
using Android.Media;
using Android.Content;
using Android.Media.Session;

using Wave;
using Wave.Code.Audio;
using Wave.Code.Crypto;
using Wave.GeneralStructedClasses;

namespace Wave.Code.WaveService
{
    public sealed class WaveServiceBinder : Binder
    {
        public WavePlaybackService Service { get; }
        public WaveServiceBinder(WavePlaybackService service) => Service = service;
    }

    internal sealed class WaveMediaSessionCallback : MediaSession.Callback
    {
        private readonly WavePlaybackService _service;
        public WaveMediaSessionCallback(WavePlaybackService service) => _service = service;

        public override void OnPlay() => _service.ResumeOrPlayFirst();
        public override void OnPause() => _service.PausePlayback();
        public override void OnSkipToNext() => _service.PlayNext(fromAutoCompletion: false);
        public override void OnSkipToPrevious() => _service.PlayPrevious();
        public override void OnSeekTo(long pos) => _service.SeekTo((int)pos);
        public override void OnStop() => _service.StopPlaybackAndService();
    }

    internal sealed class NoisyAudioReceiver : BroadcastReceiver
    {
        private readonly Action _onNoisy;
        public NoisyAudioReceiver(Action onNoisy) => _onNoisy = onNoisy;

        public override void OnReceive(Context? context, Intent? intent)
        {
            if (intent?.Action == AudioManager.ActionAudioBecomingNoisy)
            {
                _onNoisy();
            }
        }
    }

    [Service(
        Exported = false,
        ForegroundServiceType = Android.Content.PM.ForegroundService.TypeMediaPlayback)]
    public class WavePlaybackService : Service, AudioManager.IOnAudioFocusChangeListener
    {
        public const string ActionPrev = "wave.action.PREV";
        public const string ActionPlayPause = "wave.action.PLAY_PAUSE";
        public const string ActionNext = "wave.action.NEXT";
        public const string ActionStop = "wave.action.STOP";

        private const string ChannelId = "wave_media_playback";
        private const int NotificationId = 4101;
        private const int IdleReleaseDelayMs = 60_000;
        private const int BufferingTimeoutMs = 28_000;
        private const int HeartbeatIntervalMs = 20_000;
        private const int MaxHistoryCount = 200;
        private const int MaxRecentIds = 25;

        private readonly List<StreamTrack> _playlist = new();
        private readonly List<StreamTrack> _playHistory = new();
        private readonly List<string> _recentTrackIds = new();
        private readonly Random _rng = new();
        private readonly HttpClient _http = new(new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(5),
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            AutomaticDecompression = System.Net.DecompressionMethods.All,
            UseProxy = false
        })
        {
            Timeout = TimeSpan.FromSeconds(18)
        };
        private readonly HttpClient _streamHttp = new(new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(8),
            PooledConnectionLifetime = TimeSpan.FromMinutes(10),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            AutomaticDecompression = System.Net.DecompressionMethods.None,
            UseProxy = false
        })
        {
            Timeout = Timeout.InfiniteTimeSpan
        };
        private readonly AudioEffectsController _audioEffects = new();

        private WaveServiceBinder? _binder;
        private MediaPlayer? _player;
        private EncryptedStreamDataSource? _playerDataSource;

        private MediaPlayer? _nextPlayer;
        private EncryptedStreamDataSource? _nextDataSource;
        private StreamTrack? _nextTrack;
        private bool _nextPlayerPrepared;
        private bool _nextPlayerChained;

        private MediaSession? _mediaSession;
        private Handler? _serviceHandler;
        private AudioManager? _audioManager;
#pragma warning disable CA1416
        private AudioFocusRequestClass? _focusRequest;
#pragma warning restore CA1416
        private NoisyAudioReceiver? _noisyReceiver;
        private bool _noisyRegistered;
        private bool _hasAudioFocus;
        private bool _pausedByFocusLoss;
        private float _focusDuckMultiplier = 1.0f;

        private NotificationManager? _nm;
        private PendingIntent? _openPi;
        private PendingIntent? _prevPi;
        private PendingIntent? _playPausePi;
        private PendingIntent? _nextPi;
        private PendingIntent? _stopPi;
        private Notification.Action? _prevAction;
        private Notification.Action? _nextAction;
        private Notification.Action? _playAction;
        private Notification.Action? _pauseAction;
        private Notification.MediaStyle? _mediaStyle;

        private Action? _idleReleaseRunnable;
        private Action? _bufferingTimeoutRunnable;
        private Action? _heartbeatRunnable;

        private CancellationTokenSource? _loadCts;
        private CancellationTokenSource? _preloadCts;
        private int _playGeneration;
        private int _preloadGeneration;

        private string _serverUrl = "";
        private string _deviceId = "";
        private string? _streamToken;
        /// <summary>Bearer-токен авторизованного аккаунта Wave (если пользователь вошёл в систему).</summary>
        private string? _accountToken;
        private string _artistFilter = "";
        private string _queryFilter = "";
        private string _boundWifiHost = "";
        private string _currentTrackId = "";
        private StreamTrack? _currentTrack;
        private int _currentIndex = -1;
        private int _historyIndex = -1;
        private int _savedPositionMs;
        private int _lastDurationMs;
        private bool _isPrepared;
        private bool _isBuffering;
        private bool _isStreamEncrypted;
        private bool _isShuffle;
        private RepeatMode _repeatMode = RepeatMode.Off;
        private bool _constantVolumeEnabled;
        private string _lastError = "";

        private string _lastNotifTrackId = "";
        private bool _lastNotifPlaying;
        private bool _lastNotifBuffering;
        private bool _notifInitialized;

        public event Action? StateChanged;

        public StreamTrack? CurrentTrack =>
            _currentTrack ?? (_currentIndex >= 0 && _currentIndex < _playlist.Count ? _playlist[_currentIndex] : null);

        public string CurrentTrackId => _currentTrackId;

        public bool IsPlaying
        {
            get
            {
                var p = _player;
                if (p == null || !_isPrepared) return false;
                try { return p.IsPlaying; }
                catch { return false; }
            }
        }

        public bool IsPrepared => _isPrepared;
        public bool IsBuffering => _isBuffering;
        public bool IsStreamEncrypted => _isStreamEncrypted;

        public int PositionMs
        {
            get
            {
                var p = _player;
                if (p == null || !_isPrepared) return _savedPositionMs;
                try { return Math.Max(0, p.CurrentPosition); }
                catch { return _savedPositionMs; }
            }
        }

        public int DurationMs
        {
            get
            {
                var p = _player;
                if (p == null || !_isPrepared) return _lastDurationMs;
                try { return Math.Max(p.Duration, 0); }
                catch { return _lastDurationMs; }
            }
        }

        public string LastError => _lastError;

        public override void OnCreate()
        {
            base.OnCreate();
            _binder = new WaveServiceBinder(this);
            _serviceHandler = new Handler(Looper.MainLooper!);
            _audioManager = GetSystemService(AudioService) as AudioManager;
            _nm = GetSystemService(NotificationService) as NotificationManager;

            _noisyReceiver = new NoisyAudioReceiver(PausePlayback);
            RegisterNoisyReceiver();
            EnsureChannelAndSession();
            InitNotificationCache();
            ScheduleHeartbeat();
        }

        public override IBinder? OnBind(Intent? intent) => _binder;

        public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
        {
            EnsureChannelAndSession();
            PromoteForeground();

            switch (intent?.Action)
            {
                case ActionPrev:
                    PlayPrevious();
                    break;
                case ActionPlayPause:
                    TogglePlayPause();
                    break;
                case ActionNext:
                    PlayNext(fromAutoCompletion: false);
                    break;
                case ActionStop:
                    StopPlaybackAndService();
                    return StartCommandResult.NotSticky;
            }

            if (!IsPlaying && !_isBuffering && intent?.Action == null)
            {
                DetachForeground();
            }

            return StartCommandResult.Sticky;
        }

        public override void OnTaskRemoved(Intent? rootIntent)
        {
            if (!IsPlaying && !_isBuffering)
            {
                StopPlaybackAndService();
            }
            base.OnTaskRemoved(rootIntent);
        }

        public void ConfigureClient(string serverUrl, string deviceId, string? streamToken)
        {
            string normalized = WaveStreamCrypto.NormalizeBaseUrl(serverUrl);
            bool serverChanged = !string.Equals(_serverUrl, normalized, StringComparison.OrdinalIgnoreCase)
                                 || !string.Equals(_deviceId, deviceId, StringComparison.Ordinal)
                                 || !string.Equals(_streamToken, streamToken, StringComparison.Ordinal);

            _serverUrl = normalized;
            _deviceId = deviceId ?? "";
            _streamToken = string.IsNullOrWhiteSpace(streamToken) ? null : streamToken.Trim();

            if (serverChanged)
            {
                WaveStreamCrypto.ClearSession();
                ReleaseNextPlayer();
            }

            if (!string.IsNullOrEmpty(_serverUrl) && !string.IsNullOrEmpty(_deviceId))
            {
                _ = SendHeartbeatOnceAsync();
            }
        }

        /// <summary>Передаёт сервису токен авторизованного аккаунта для персональных рекомендаций.</summary>
        public void SetAccountToken(string? accountToken)
        {
            _accountToken = string.IsNullOrWhiteSpace(accountToken) ? null : accountToken.Trim();
        }

        public void SetPlaylist(IList<StreamTrack> tracks, string serverUrl)
        {
            SetPlaylist(tracks, serverUrl, _artistFilter, _queryFilter);
        }

        public void SetPlaylist(IList<StreamTrack> tracks, string serverUrl, string artistFilter, string queryFilter)
        {
            string normalized = WaveStreamCrypto.NormalizeBaseUrl(serverUrl);
            string newArtist = artistFilter ?? "";
            string newQuery = queryFilter ?? "";
            bool filterChanged = !string.Equals(_artistFilter, newArtist, StringComparison.Ordinal)
                                 || !string.Equals(_queryFilter, newQuery, StringComparison.Ordinal)
                                 || !string.Equals(_serverUrl, normalized, StringComparison.OrdinalIgnoreCase);

            _serverUrl = normalized;
            _artistFilter = newArtist;
            _queryFilter = newQuery;

            _playlist.Clear();
            _playlist.AddRange(tracks);

            _currentIndex = string.IsNullOrEmpty(_currentTrackId)
                ? -1
                : _playlist.FindIndex(t => t.Id == _currentTrackId);

            if (_currentIndex >= 0 && _currentIndex < _playlist.Count)
            {
                _currentTrack = _playlist[_currentIndex];
            }

            if (filterChanged && _isPrepared && IsPlaying && _repeatMode != RepeatMode.One)
            {
                SchedulePreloadNextTrack();
            }

            NotifyUiChanged();
        }

        public void SetModes(bool isShuffle, RepeatMode repeatMode)
        {
            bool changed = _isShuffle != isShuffle || _repeatMode != repeatMode;
            _isShuffle = isShuffle;
            _repeatMode = repeatMode;

            if (changed)
            {
                ReleaseNextPlayer();
                if (_isPrepared && _repeatMode != RepeatMode.One)
                {
                    SchedulePreloadNextTrack();
                }
            }
        }

        public void SetEqualizerSettings(EqualizerSettings settings)
        {
            _audioEffects.UpdateEqualizer(settings);
        }

        public void SetConstantVolume(bool enabled)
        {
            _constantVolumeEnabled = enabled;
            _audioEffects.SetConstantVolumeEnabled(enabled);
            ApplyPlayerVolume();
            _audioEffects.ApplyTrackLoudnessBoost(CurrentTrack);
        }

        public void UpdateTrackLikeState(string trackId, bool isLiked, int likeCount)
        {
            if (string.IsNullOrWhiteSpace(trackId)) return;

            for (int i = 0; i < _playlist.Count; i++)
            {
                if (_playlist[i].Id == trackId)
                {
                    _playlist[i].IsLiked = isLiked;
                    _playlist[i].LikeCount = Math.Max(0, likeCount);
                }
            }

            if (_currentTrack != null && _currentTrack.Id == trackId)
            {
                _currentTrack.IsLiked = isLiked;
                _currentTrack.LikeCount = Math.Max(0, likeCount);
            }

            if (_nextTrack != null && _nextTrack.Id == trackId)
            {
                _nextTrack.IsLiked = isLiked;
                _nextTrack.LikeCount = Math.Max(0, likeCount);
            }

            for (int i = 0; i < _playHistory.Count; i++)
            {
                if (_playHistory[i].Id == trackId)
                {
                    _playHistory[i].IsLiked = isLiked;
                    _playHistory[i].LikeCount = Math.Max(0, likeCount);
                }
            }

            NotifyUiChanged();
        }

        public void PlayAt(int index, int startPositionMs = 0)
        {
            if (index < 0 || index >= _playlist.Count) return;

            var track = _playlist[index];
            PushToHistory(track);
            // Фиксируем явно запущенный трек в серверном стеке истории, чтобы «Назад» работало точно
            _ = CommitTrackOnServerAsync(track.Id);
            PlayTrackInternal(track, index, startPositionMs);
        }

        private void PlayTrackInternal(StreamTrack track, int playlistIndex, int startPositionMs = 0, StreamTrack? preloadHint = null)
        {
            CancelIdleReleaseTimer();
            CancelBufferingTimeout();
            CancelPendingLoads();
            CancelPreload();
            ReleaseNextPlayer();
            EnsureChannelAndSession();

            int generation = Interlocked.Increment(ref _playGeneration);
            var cts = new CancellationTokenSource();
            _loadCts = cts;
            var ct = cts.Token;

            _pausedByFocusLoss = false;
            _focusDuckMultiplier = 1.0f;
            _currentIndex = playlistIndex;
            _currentTrack = track;
            _currentTrackId = track.Id;
            RecordRecentTrack(track.Id);

            _savedPositionMs = Math.Max(0, startPositionMs);
            if (startPositionMs == 0) _lastDurationMs = 0;
            _isPrepared = false;
            _isBuffering = true;
            _isStreamEncrypted = false;
            _lastError = "";

            ReleasePlayer();
            if (!RequestAudioFocus())
            {
                _isBuffering = false;
                _lastError = "Аудиофокус занят другим приложением";
                DetachForeground();
                UpdateMediaSessionAndNotification(forceNotify: true);
                NotifyUiChanged();
                return;
            }

            BindWifiIfNeeded(_serverUrl);
            UpdateMediaSessionAndNotification(forceNotify: true);
            PromoteForeground();
            NotifyUiChanged();
            ScheduleBufferingTimeout();

            string serverUrl = _serverUrl;
            string deviceId = _deviceId;
            string? token = _streamToken;

            _ = Task.Run(async () =>
            {
                EncryptedStreamDataSource? opened = null;
                try
                {
                    opened = await EncryptedStreamDataSource.OpenAsync(
                        _streamHttp,
                        serverUrl,
                        track.StreamUrl,
                        deviceId,
                        token,
                        ct).ConfigureAwait(false);
                }
                catch (System.OperationCanceledException)
                {
                    DisposeDataSourceOnlyAsync(opened);
                    return;
                }
                catch (Exception ex)
                {
                    DisposeDataSourceOnlyAsync(opened);
                    _serviceHandler?.Post(() =>
                    {
                        if (generation != Volatile.Read(ref _playGeneration)) return;
                        CancelBufferingTimeout();
                        _isBuffering = false;
                        _lastError = $"Не удалось открыть поток: {ex.GetType().Name}: {ex.Message}";
                        AbandonAudioFocus();
                        DetachForeground();
                        UpdateMediaSessionAndNotification(forceNotify: true);
                        NotifyUiChanged();
                    });
                    return;
                }

                _serviceHandler?.Post(() =>
                {
                    if (generation != Volatile.Read(ref _playGeneration) || ct.IsCancellationRequested)
                    {
                        DisposeDataSourceOnlyAsync(opened);
                        return;
                    }

                    StartPreparedDataSource(track, opened, generation, startPositionMs, preloadHint);
                });
            }, ct);
        }

        private void StartPreparedDataSource(
            StreamTrack track,
            EncryptedStreamDataSource dataSource,
            int generation,
            int startPositionMs,
            StreamTrack? preloadHint)
        {
            ReleasePlayer();

            var mp = new MediaPlayer();
            AttachPlayerHandlers(mp, generation, startPositionMs, preloadHint);

            _player = mp;
            _playerDataSource = dataSource;
            _isStreamEncrypted = dataSource.IsEncrypted;

            try
            {
                mp.SetWakeMode(ApplicationContext, WakeLockFlags.Partial);
                mp.SetAudioAttributes(new AudioAttributes.Builder()
                    .SetContentType(AudioContentType.Music)!
                    .SetUsage(AudioUsageKind.Media)!
                    .Build()!);
                mp.SetDataSource(dataSource);
                mp.PrepareAsync();
                ScheduleBufferingTimeout();
            }
            catch (Exception ex)
            {
                CancelBufferingTimeout();
                _isBuffering = false;
                _lastError = $"Не удалось запустить поток: {ex.GetType().Name}: {ex.Message}";
                ReleasePlayer();
                AbandonAudioFocus();
                DetachForeground();
                UpdateMediaSessionAndNotification(forceNotify: true);
                NotifyUiChanged();
            }
        }

        private void AttachPlayerHandlers(MediaPlayer mp, int generation, int startPositionMs, StreamTrack? preloadHint)
        {
            mp.Prepared += (_, _) =>
            {
                if (!ReferenceEquals(_player, mp) || generation != Volatile.Read(ref _playGeneration)) return;

                try
                {
                    CancelBufferingTimeout();
                    _isPrepared = true;
                    _isBuffering = false;
                    _lastDurationMs = Math.Max(mp.Duration, 0);

                    if (startPositionMs > 0 && _lastDurationMs > 500)
                    {
                        int clamped = Math.Clamp(startPositionMs, 0, _lastDurationMs - 500);
                        mp.SeekTo(clamped);
                    }
                    _savedPositionMs = 0;

                    _audioEffects.AttachToSession(mp.AudioSessionId);
                    _audioEffects.ApplyTrackLoudnessBoost(_currentTrack);
                    ApplyPlayerVolume();

                    mp.Start();
                    PromoteForeground();
                    UpdateMediaSessionAndNotification(forceNotify: true);
                    NotifyUiChanged();

                    if (_repeatMode != RepeatMode.One)
                    {
                        SchedulePreloadNextTrack(preloadHint);
                    }
                }
                catch
                {
                    // плеер уже освобождён или заменён при быстром переключении
                }
            };

            mp.Completion += (_, _) =>
            {
                if (!ReferenceEquals(_player, mp) || generation != Volatile.Read(ref _playGeneration)) return;
                try
                {
                    HandleTrackCompletion();
                }
                catch
                {
                    // ignore stale completion
                }
            };

            mp.Error += (_, e) =>
            {
                e.Handled = true;
                if (!ReferenceEquals(_player, mp) || generation != Volatile.Read(ref _playGeneration)) return;

                CancelBufferingTimeout();
                _isPrepared = false;
                _isBuffering = false;
                _lastError = $"Ошибка воспроизведения (код {e.What})";
                ReleasePlayer();
                ReleaseNextPlayer();
                AbandonAudioFocus();
                DetachForeground();
                UpdateMediaSessionAndNotification(forceNotify: true);
                NotifyUiChanged();
            };
        }

        private void HandleTrackCompletion()
        {
            if (_repeatMode == RepeatMode.One && CurrentTrack != null)
            {
                var p = _player;
                if (p != null && _isPrepared)
                {
                    try
                    {
                        _savedPositionMs = 0;
                        p.SeekTo(0);
                        _audioEffects.ApplyTrackLoudnessBoost(CurrentTrack);
                        ApplyPlayerVolume();
                        p.Start();
                        PromoteForeground();
                        UpdateMediaSessionAndNotification(forceNotify: true);
                        NotifyUiChanged();
                        return;
                    }
                    catch { }
                }
                PlayTrackInternal(CurrentTrack, _currentIndex, 0);
                return;
            }

            if (_nextPlayer != null && _nextPlayerPrepared && _nextTrack != null)
            {
                PromotePreloadedNextPlayer();
                return;
            }

            PlayNext(fromAutoCompletion: true);
        }

        private void PromotePreloadedNextPlayer()
        {
            var nextMp = _nextPlayer;
            var nextDs = _nextDataSource;
            var nextTr = _nextTrack;
            bool wasChained = _nextPlayerChained;

            _nextPlayer = null;
            _nextDataSource = null;
            _nextTrack = null;
            _nextPlayerPrepared = false;
            _nextPlayerChained = false;

            if (nextMp == null || nextDs == null || nextTr == null)
            {
                PlayNext(fromAutoCompletion: true);
                return;
            }

            CancelIdleReleaseTimer();
            CancelBufferingTimeout();
            CancelPendingLoads();
            int generation = Interlocked.Increment(ref _playGeneration);

            var oldPlayer = _player;
            var oldDs = _playerDataSource;

            _player = nextMp;
            _playerDataSource = nextDs;
            _currentTrack = nextTr;
            _currentTrackId = nextTr.Id;
            _currentIndex = FindTrackIndex(nextTr);
            _isStreamEncrypted = nextDs.IsEncrypted;
            _isPrepared = true;
            _isBuffering = false;
            _savedPositionMs = 0;
            _lastError = "";

            try { _lastDurationMs = Math.Max(nextMp.Duration, 0); }
            catch { _lastDurationMs = 0; }

            PushToHistory(nextTr);
            RecordRecentTrack(nextTr.Id);

            AttachPlayerHandlers(nextMp, generation, 0, null);
            try
            {
                _audioEffects.AttachToSession(nextMp.AudioSessionId);
                _audioEffects.ApplyTrackLoudnessBoost(nextTr);
                ApplyPlayerVolume();

                if (!wasChained || !nextMp.IsPlaying)
                {
                    nextMp.Start();
                }
            }
            catch
            {
                // если предзагруженный плеер стал недействительным — перезапустим чисто
                PlayTrackInternal(nextTr, _currentIndex, 0);
                return;
            }

            oldDs?.RequestClose();
            _ = Task.Run(() => DisposeMediaPlayerInstance(oldPlayer, oldDs));

            PromoteForeground();
            UpdateMediaSessionAndNotification(forceNotify: true);
            NotifyUiChanged();

            if (_repeatMode != RepeatMode.One)
            {
                SchedulePreloadNextTrack();
            }
        }

        private void SchedulePreloadNextTrack(StreamTrack? explicitHint = null)
        {
            if (string.IsNullOrEmpty(_serverUrl) && _playlist.Count == 0) return;

            CancelPreload();
            int preloadGen = Interlocked.Increment(ref _preloadGeneration);
            var cts = new CancellationTokenSource();
            _preloadCts = cts;
            var ct = cts.Token;

            string? currentId = _currentTrack?.Id;
            bool shuffle = _isShuffle;
            RepeatMode repeat = _repeatMode;
            string artistFilter = _artistFilter;
            string queryFilter = _queryFilter;
            string serverUrl = _serverUrl;
            string deviceId = _deviceId;
            string? token = _streamToken;
            var recentSnapshot = new List<string>(_recentTrackIds);

            _ = Task.Run(async () =>
            {
                EncryptedStreamDataSource? ds = null;
                try
                {
                    StreamTrack? target = explicitHint;
                    if (target == null)
                    {
                        var serverChoice = await RequestNextTrackFromServerAsync(
                            serverUrl,
                            deviceId,
                            token,
                            currentId,
                            shuffle,
                            repeat,
                            "next",
                            artistFilter,
                            queryFilter,
                            recentSnapshot,
                            commit: false, // Предзагрузка не должна портить стек истории воспроизведения
                            ct).ConfigureAwait(false);
                        target = serverChoice?.Track;
                    }

                    if (target == null && !ct.IsCancellationRequested)
                    {
                        target = PickFallbackNextTrack(fromAutoCompletion: true);
                    }

                    if (target == null || ct.IsCancellationRequested) return;
                    if (repeat == RepeatMode.Off && !shuffle && _playlist.Count > 0 && _currentIndex == _playlist.Count - 1)
                    {
                        return;
                    }

                    ds = await EncryptedStreamDataSource.OpenAsync(
                        _streamHttp,
                        serverUrl,
                        target.StreamUrl,
                        deviceId,
                        token,
                        ct).ConfigureAwait(false);

                    var readyDs = ds;
                    ds = null;
                    _serviceHandler?.Post(() =>
                    {
                        if (preloadGen != Volatile.Read(ref _preloadGeneration) || ct.IsCancellationRequested)
                        {
                            DisposeDataSourceOnlyAsync(readyDs);
                            return;
                        }

                        PrepareNextPlayerOnMainThread(target, readyDs, preloadGen);
                    });
                }
                catch (System.OperationCanceledException)
                {
                    DisposeDataSourceOnlyAsync(ds);
                }
                catch
                {
                    DisposeDataSourceOnlyAsync(ds);
                }
            }, ct);
        }

        private void PrepareNextPlayerOnMainThread(StreamTrack target, EncryptedStreamDataSource ds, int preloadGen)
        {
            ReleaseNextPlayer();

            var nextMp = new MediaPlayer();
            _nextPlayer = nextMp;
            _nextDataSource = ds;
            _nextTrack = target;
            _nextPlayerPrepared = false;
            _nextPlayerChained = false;

            nextMp.Prepared += (_, _) =>
            {
                if (!ReferenceEquals(_nextPlayer, nextMp) || preloadGen != Volatile.Read(ref _preloadGeneration)) return;
                try
                {
                    _nextPlayerPrepared = true;
                    float vol = _audioEffects.ComputeOutputVolume(target, _focusDuckMultiplier);
                    nextMp.SetVolume(vol, vol);

                    var cur = _player;
                    if (cur != null && _isPrepared && _repeatMode != RepeatMode.One)
                    {
                        cur.SetNextMediaPlayer(nextMp);
                        _nextPlayerChained = true;
                    }
                }
                catch
                {
                    _nextPlayerChained = false;
                }
            };

            nextMp.Error += (_, e) =>
            {
                e.Handled = true;
                if (ReferenceEquals(_nextPlayer, nextMp))
                {
                    ReleaseNextPlayer();
                }
            };

            try
            {
                nextMp.SetWakeMode(ApplicationContext, WakeLockFlags.Partial);
                nextMp.SetAudioAttributes(new AudioAttributes.Builder()
                    .SetContentType(AudioContentType.Music)!
                    .SetUsage(AudioUsageKind.Media)!
                    .Build()!);
                nextMp.SetDataSource(ds);
                nextMp.PrepareAsync();
            }
            catch
            {
                ReleaseNextPlayer();
            }
        }

        public void TogglePlayPause()
        {
            if (_player == null)
            {
                ResumeOrPlayFirst();
                return;
            }
            if (!_isPrepared) return;

            if (IsPlaying) PausePlayback();
            else ResumeOrPlayFirst();
        }

        public void ResumeOrPlayFirst()
        {
            CancelIdleReleaseTimer();
            _pausedByFocusLoss = false;
            _focusDuckMultiplier = 1.0f;

            var p = _player;
            if (p == null)
            {
                if (_currentTrack != null)
                {
                    PlayTrackInternal(_currentTrack, _currentIndex, _savedPositionMs);
                    return;
                }
                if (_playlist.Count > 0)
                {
                    PlayAt(0, _savedPositionMs);
                }
                return;
            }
            if (!_isPrepared) return;

            if (!IsPlaying)
            {
                if (!RequestAudioFocus()) return;
                try
                {
                    _audioEffects.ApplyTrackLoudnessBoost(_currentTrack);
                    ApplyPlayerVolume();
                    p.Start();
                    PromoteForeground();
                    UpdateMediaSessionAndNotification(forceNotify: true);
                    NotifyUiChanged();
                }
                catch
                {
                    if (_currentTrack != null) PlayTrackInternal(_currentTrack, _currentIndex, _savedPositionMs);
                }
            }
        }

        public void PausePlayback()
        {
            var p = _player;
            if (p != null && _isPrepared && IsPlaying)
            {
                try
                {
                    _savedPositionMs = Math.Max(0, p.CurrentPosition);
                    _lastDurationMs = Math.Max(p.Duration, 0);
                    p.Pause();
                }
                catch { }
                DetachForeground();
                ScheduleIdleReleaseTimer();
                UpdateMediaSessionAndNotification(forceNotify: true);
                NotifyUiChanged();
            }
        }

        public void PlayPrevious()
        {
            if (_playlist.Count == 0 && _playHistory.Count == 0) return;

            if (_historyIndex > 0 && _historyIndex < _playHistory.Count)
            {
                _historyIndex--;
                var prevTrack = _playHistory[_historyIndex];
                int prevIdx = FindTrackIndex(prevTrack);
                PlayTrackInternal(prevTrack, prevIdx);
                return;
            }

            if (_isShuffle)
            {
                var p = _player;
                if (p != null && _isPrepared)
                {
                    try
                    {
                        CancelIdleReleaseTimer();
                        _savedPositionMs = 0;
                        p.SeekTo(0);
                        if (!p.IsPlaying && RequestAudioFocus())
                        {
                            ApplyPlayerVolume();
                            p.Start();
                            PromoteForeground();
                        }
                        UpdateMediaSessionAndNotification(forceNotify: true);
                        NotifyUiChanged();
                        return;
                    }
                    catch { }
                }
                if (_currentTrack != null) PlayTrackInternal(_currentTrack, _currentIndex, 0);
                else if (_playlist.Count > 0) PlayAt(0);
                return;
            }

            if (_playlist.Count == 0) return;

            int prev = _currentIndex <= 0 ? _playlist.Count - 1 : _currentIndex - 1;
            var track = _playlist[prev];
            _playHistory.Insert(0, track);
            if (_playHistory.Count > MaxHistoryCount)
            {
                _playHistory.RemoveAt(_playHistory.Count - 1);
            }
            _historyIndex = 0;
            PlayTrackInternal(track, prev);
        }

        public void PlayNext(bool fromAutoCompletion)
        {
            if (_playlist.Count == 0 && (_historyIndex < 0 || _historyIndex >= _playHistory.Count - 1) && string.IsNullOrEmpty(_serverUrl))
            {
                return;
            }

            if (fromAutoCompletion && _repeatMode == RepeatMode.One && CurrentTrack != null)
            {
                var p = _player;
                if (p != null && _isPrepared)
                {
                    try
                    {
                        _savedPositionMs = 0;
                        p.SeekTo(0);
                        _audioEffects.ApplyTrackLoudnessBoost(CurrentTrack);
                        ApplyPlayerVolume();
                        p.Start();
                        PromoteForeground();
                        UpdateMediaSessionAndNotification(forceNotify: true);
                        NotifyUiChanged();
                        return;
                    }
                    catch { }
                }
                PlayTrackInternal(CurrentTrack, _currentIndex, 0);
                return;
            }

            if (_historyIndex >= 0 && _historyIndex < _playHistory.Count - 1)
            {
                _historyIndex++;
                var forwardTrack = _playHistory[_historyIndex];
                int forwardIdx = FindTrackIndex(forwardTrack);
                PlayTrackInternal(forwardTrack, forwardIdx);
                return;
            }

            if (_nextPlayer != null && _nextPlayerPrepared && _nextTrack != null)
            {
                PromotePreloadedNextPlayer();
                return;
            }

            if (!string.IsNullOrEmpty(_serverUrl))
            {
                CancelPendingLoads();
                CancelPreload();
                int generation = Interlocked.Increment(ref _playGeneration);
                var cts = new CancellationTokenSource();
                _loadCts = cts;
                var ct = cts.Token;

                string serverUrl = _serverUrl;
                string deviceId = _deviceId;
                string? token = _streamToken;
                string? currentId = _currentTrack?.Id;
                bool shuffle = _isShuffle;
                RepeatMode repeat = _repeatMode;
                string artistFilter = _artistFilter;
                string queryFilter = _queryFilter;
                var recentSnapshot = new List<string>(_recentTrackIds);

                _isBuffering = true;
                UpdateMediaSessionAndNotification(forceNotify: true);
                NotifyUiChanged();

                _ = Task.Run(async () =>
                {
                    var choice = await RequestNextTrackFromServerAsync(
                        serverUrl,
                        deviceId,
                        token,
                        currentId,
                        shuffle,
                        repeat,
                        "next",
                        artistFilter,
                        queryFilter,
                        recentSnapshot,
                        commit: true,
                        ct).ConfigureAwait(false);

                    _serviceHandler?.Post(() =>
                    {
                        if (generation != Volatile.Read(ref _playGeneration) || ct.IsCancellationRequested) return;

                        if (choice?.Track != null)
                        {
                            int idx = FindTrackIndex(choice.Track);
                            PushToHistory(choice.Track);
                            PlayTrackInternal(choice.Track, idx, 0, choice.PreloadTrack);
                            return;
                        }

                        var fallback = PickFallbackNextTrack(fromAutoCompletion);
                        if (fallback != null)
                        {
                            int idx = FindTrackIndex(fallback);
                            PushToHistory(fallback);
                            PlayTrackInternal(fallback, idx);
                        }
                        else
                        {
                            StopAfterEnd();
                        }
                    });
                }, ct);
                return;
            }

            var localNext = PickFallbackNextTrack(fromAutoCompletion);
            if (localNext != null)
            {
                int idx = FindTrackIndex(localNext);
                PushToHistory(localNext);
                PlayTrackInternal(localNext, idx);
            }
            else
            {
                StopAfterEnd();
            }
        }

        private StreamTrack? PickFallbackNextTrack(bool fromAutoCompletion)
        {
            if (_playlist.Count == 0) return null;

            if (_isShuffle)
            {
                if (_playlist.Count == 1)
                {
                    if (!fromAutoCompletion || _repeatMode != RepeatMode.Off) return _playlist[0];
                    return null;
                }
                int idx = PickRandomIndex(_currentIndex);
                return _playlist[idx];
            }

            int next = _currentIndex + 1;
            if (next >= _playlist.Count)
            {
                if (fromAutoCompletion && _repeatMode == RepeatMode.Off) return null;
                next = 0;
            }
            return _playlist[next];
        }

        private sealed class ServerNextResult
        {
            public StreamTrack? Track { get; init; }
            public StreamTrack? PreloadTrack { get; init; }
        }

        private async Task<ServerNextResult?> RequestNextTrackFromServerAsync(
            string serverUrl,
            string deviceId,
            string? token,
            string? currentTrackId,
            bool shuffle,
            RepeatMode repeatMode,
            string direction,
            string artistFilter,
            string queryFilter,
            List<string> recentIds,
            bool commit,
            CancellationToken ct)
        {
            try
            {
                string repeatStr = repeatMode switch
                {
                    RepeatMode.One => "one",
                    RepeatMode.All => "all",
                    _ => "off"
                };

                string json = BuildNextTrackRequestJson(
                    currentTrackId,
                    shuffle,
                    repeatStr,
                    direction,
                    artistFilter,
                    queryFilter,
                    recentIds,
                    deviceId,
                    commit);

                using var req = new HttpRequestMessage(HttpMethod.Post, $"{serverUrl}/api/playback/next")
                {
                    Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                };
                WaveStreamCrypto.AttachClientHeaders(req, deviceId, token, WaveStreamCrypto.CurrentSession?.SessionId);
                if (!string.IsNullOrEmpty(_accountToken))
                {
                    req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accountToken);
                }

                using var resp = await _http.SendAsync(req, ct).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode) return null;

                string body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object) return null;

                StreamTrack? mainTrack = null;
                if (root.TryGetProperty("track", out var trackEl) && trackEl.ValueKind == JsonValueKind.Object)
                {
                    mainTrack = ParseTrackObject(trackEl, serverUrl);
                }
                if (mainTrack == null) return null;

                StreamTrack? preload = null;
                if (root.TryGetProperty("preloadTrack", out var preEl) && preEl.ValueKind == JsonValueKind.Object)
                {
                    preload = ParseTrackObject(preEl, serverUrl);
                }
                else if (root.TryGetProperty("preload_track", out var preElSnake) && preElSnake.ValueKind == JsonValueKind.Object)
                {
                    preload = ParseTrackObject(preElSnake, serverUrl);
                }

                return new ServerNextResult
                {
                    Track = mainTrack,
                    PreloadTrack = preload
                };
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Уведомляет сервер о фактически запущенном треке для корректной работы кнопки «Назад».</summary>
        private async Task CommitTrackOnServerAsync(string trackId)
        {
            string serverUrl = _serverUrl;
            string deviceId = _deviceId;
            if (string.IsNullOrEmpty(serverUrl) || string.IsNullOrEmpty(trackId)) return;

            try
            {
                string json;
                using (var ms = new MemoryStream())
                {
                    using (var w = new Utf8JsonWriter(ms))
                    {
                        w.WriteStartObject();
                        w.WriteString("trackId", trackId);
                        w.WriteString("deviceId", deviceId ?? "");
                        w.WriteEndObject();
                    }
                    json = System.Text.Encoding.UTF8.GetString(ms.ToArray());
                }

                using var req = new HttpRequestMessage(HttpMethod.Post, $"{serverUrl}/api/playback/commit")
                {
                    Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                };
                WaveStreamCrypto.AttachClientHeaders(req, deviceId, _streamToken, WaveStreamCrypto.CurrentSession?.SessionId);
                if (!string.IsNullOrEmpty(_accountToken))
                {
                    req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accountToken);
                }
                using var _ = await _http.SendAsync(req).ConfigureAwait(false);
            }
            catch
            {
                // Не прерываем локальное воспроизведение при временной сетевой ошибке
            }
        }

        private static string BuildNextTrackRequestJson(
            string? currentTrackId,
            bool shuffle,
            string repeatStr,
            string direction,
            string artistFilter,
            string queryFilter,
            List<string> recentIds,
            string deviceId,
            bool commit)
        {
            using var ms = new MemoryStream();
            using (var w = new Utf8JsonWriter(ms))
            {
                w.WriteStartObject();
                if (!string.IsNullOrEmpty(currentTrackId)) w.WriteString("currentTrackId", currentTrackId);
                else w.WriteNull("currentTrackId");
                w.WriteBoolean("shuffle", shuffle);
                w.WriteString("repeatMode", repeatStr);
                w.WriteString("direction", direction);
                w.WriteBoolean("commit", commit);
                if (!string.IsNullOrWhiteSpace(artistFilter)) w.WriteString("artistFilter", artistFilter);
                else w.WriteNull("artistFilter");
                if (!string.IsNullOrWhiteSpace(queryFilter)) w.WriteString("queryFilter", queryFilter);
                else w.WriteNull("queryFilter");
                w.WriteStartArray("recentIds");
                for (int i = 0; i < recentIds.Count; i++) w.WriteStringValue(recentIds[i]);
                w.WriteEndArray();
                w.WriteString("deviceId", deviceId ?? "");
                w.WriteEndObject();
            }
            return System.Text.Encoding.UTF8.GetString(ms.ToArray());
        }

        private static StreamTrack? ParseTrackObject(JsonElement item, string serverUrl)
        {
            string relPath = ReadStr(item, "relativePath", "relative_path");
            string directStream = ReadStr(item, "streamUrl", "stream_url");
            string streamUrl = ResolveUrl(serverUrl, directStream);
            if (string.IsNullOrEmpty(streamUrl) && !string.IsNullOrEmpty(relPath))
            {
                streamUrl = $"{serverUrl}/api/local-stream?path={System.Uri.EscapeDataString(relPath)}";
            }
            if (string.IsNullOrEmpty(streamUrl)) return null;

            string filename = ReadStr(item, "filename");
            string fallbackTitle = string.IsNullOrEmpty(filename)
                ? "Без названия"
                : Path.GetFileNameWithoutExtension(filename);

            string title = ReadStr(item, "title");
            if (string.IsNullOrWhiteSpace(title)) title = fallbackTitle;

            string artist = ReadStr(item, "artist");
            if (string.IsNullOrWhiteSpace(artist)) artist = "Неизвестный исполнитель";

            string trackKey = ReadStr(item, "trackKey", "track_key");
            string id = !string.IsNullOrWhiteSpace(trackKey)
                ? trackKey
                : ReadStr(item, "id");
            if (string.IsNullOrWhiteSpace(id)) id = !string.IsNullOrEmpty(relPath) ? relPath : filename;

            return new StreamTrack
            {
                Id = id,
                TrackKey = string.IsNullOrWhiteSpace(trackKey) ? id : trackKey,
                Title = title,
                Artist = artist,
                Duration = ReadStr(item, "duration"),
                Folder = ReadStr(item, "folder"),
                Filename = filename,
                RelativePath = relPath,
                SizeBytes = ReadLong(item, "sizeBytes", "size_bytes"),
                ModifiedAt = ReadLong(item, "modifiedAt", "modified_at"),
                StreamUrl = streamUrl,
                CoverUrl = ResolveUrl(serverUrl, ReadStr(item, "coverUrl", "cover_url")),
                LikeCount = (int)ReadLong(item, "likeCount", "like_count"),
                IsLiked = ReadBool(item, "isLiked", "is_liked"),
                LoudnessLufs = ReadNullableDouble(item, "loudnessLufs", "loudness_lufs"),
                GainDb = ReadNullableDouble(item, "gainDb", "gain_db"),
                PeakLinear = ReadNullableDouble(item, "peakLinear", "peak_linear")
            };
        }

        private static string ResolveUrl(string serverUrl, string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";
            if (raw.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || raw.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return raw;
            }
            return raw.StartsWith('/') ? serverUrl + raw : $"{serverUrl}/{raw}";
        }

        private static string ReadStr(JsonElement obj, params string[] names)
        {
            foreach (var n in names)
            {
                if (obj.TryGetProperty(n, out var v))
                {
                    if (v.ValueKind == JsonValueKind.String) return v.GetString() ?? "";
                    if (v.ValueKind == JsonValueKind.Number) return v.ToString();
                }
            }
            return "";
        }

        private static long ReadLong(JsonElement obj, params string[] names)
        {
            foreach (var n in names)
            {
                if (!obj.TryGetProperty(n, out var v)) continue;
                if (v.ValueKind == JsonValueKind.Number && v.TryGetInt64(out long l)) return l;
                if (v.ValueKind == JsonValueKind.String && long.TryParse(v.GetString(), out long s)) return s;
            }
            return 0;
        }

        private static bool ReadBool(JsonElement obj, params string[] names)
        {
            foreach (var n in names)
            {
                if (!obj.TryGetProperty(n, out var v)) continue;
                if (v.ValueKind == JsonValueKind.True) return true;
                if (v.ValueKind == JsonValueKind.False) return false;
            }
            return false;
        }

        private static double? ReadNullableDouble(JsonElement obj, params string[] names)
        {
            foreach (var n in names)
            {
                if (!obj.TryGetProperty(n, out var v)) continue;
                if (v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out double d)) return d;
                if (v.ValueKind == JsonValueKind.String &&
                    double.TryParse(v.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double s))
                {
                    return s;
                }
            }
            return null;
        }

        public void SeekTo(int ms)
        {
            var p = _player;
            if (p != null && _isPrepared)
            {
                try
                {
                    int clamped = Math.Clamp(ms, 0, Math.Max(p.Duration, 0));
                    _savedPositionMs = clamped;
                    p.SeekTo(clamped);
                    UpdateMediaSessionPlaybackStateOnly();
                    NotifyUiChanged();
                }
                catch { }
            }
            else if (p == null && CurrentTrack != null)
            {
                _savedPositionMs = Math.Clamp(ms, 0, Math.Max(_lastDurationMs, 0));
                UpdateMediaSessionPlaybackStateOnly();
                NotifyUiChanged();
            }
        }

        public void StopPlaybackAndService()
        {
            CancelIdleReleaseTimer();
            CancelBufferingTimeout();
            CancelPendingLoads();
            CancelPreload();
            CancelHeartbeat();

            _pausedByFocusLoss = false;
            _focusDuckMultiplier = 1.0f;
            _isPrepared = false;
            _isBuffering = false;
            _isStreamEncrypted = false;
            _savedPositionMs = 0;

            ReleaseNextPlayer();
            ReleasePlayer();
            _audioEffects.ReleaseEffects();
            AbandonAudioFocus();
            UnbindNetwork();

            if (_mediaSession != null)
            {
                _mediaSession.Active = false;
            }

            if (Build.VERSION.SdkInt >= BuildVersionCodes.N)
            {
                StopForeground(StopForegroundFlags.Remove);
            }
            else
            {
#pragma warning disable CA1422
                StopForeground(true);
#pragma warning restore CA1422
            }

            _nm?.Cancel(NotificationId);
            StopSelf();
            NotifyUiChanged();
        }

        public void OnAudioFocusChange(AudioFocus focusChange)
        {
            switch (focusChange)
            {
                case AudioFocus.Loss:
                    _pausedByFocusLoss = false;
                    _focusDuckMultiplier = 1.0f;
                    PausePlayback();
                    AbandonAudioFocus();
                    break;

                case AudioFocus.LossTransient:
                    _focusDuckMultiplier = 1.0f;
                    if (IsPlaying)
                    {
                        _pausedByFocusLoss = true;
                        PausePlayback();
                    }
                    break;

                case AudioFocus.LossTransientCanDuck:
                    _focusDuckMultiplier = 0.25f;
                    ApplyPlayerVolume();
                    break;

                case AudioFocus.Gain:
                    _focusDuckMultiplier = 1.0f;
                    ApplyPlayerVolume();
                    if (_pausedByFocusLoss)
                    {
                        _pausedByFocusLoss = false;
                        ResumeOrPlayFirst();
                    }
                    break;
            }
        }

        private void ApplyPlayerVolume()
        {
            var p = _player;
            if (p == null) return;
            try
            {
                float vol = _audioEffects.ComputeOutputVolume(_currentTrack, _focusDuckMultiplier);
                p.SetVolume(vol, vol);
            }
            catch { }
        }

        private void RecordRecentTrack(string trackId)
        {
            if (string.IsNullOrWhiteSpace(trackId)) return;
            _recentTrackIds.RemoveAll(id => string.Equals(id, trackId, StringComparison.Ordinal));
            _recentTrackIds.Add(trackId);
            while (_recentTrackIds.Count > MaxRecentIds)
            {
                _recentTrackIds.RemoveAt(0);
            }
        }

        private void PushToHistory(StreamTrack track)
        {
            if (_historyIndex >= 0 && _historyIndex < _playHistory.Count - 1)
            {
                _playHistory.RemoveRange(_historyIndex + 1, _playHistory.Count - (_historyIndex + 1));
            }

            if (_playHistory.Count == 0 ||
                !string.Equals(_playHistory[_playHistory.Count - 1].Id, track.Id, StringComparison.Ordinal))
            {
                _playHistory.Add(track);
                if (_playHistory.Count > MaxHistoryCount)
                {
                    _playHistory.RemoveAt(0);
                }
            }

            _historyIndex = _playHistory.Count - 1;
        }

        private int FindTrackIndex(StreamTrack track)
        {
            for (int i = 0; i < _playlist.Count; i++)
            {
                if (string.Equals(_playlist[i].Id, track.Id, StringComparison.Ordinal))
                {
                    return i;
                }
            }
            return -1;
        }

        private void StopAfterEnd()
        {
            CancelIdleReleaseTimer();
            CancelBufferingTimeout();
            CancelPendingLoads();
            CancelPreload();
            _isBuffering = false;
            _isPrepared = false;
            _isStreamEncrypted = false;
            _savedPositionMs = 0;

            ReleaseNextPlayer();
            ReleasePlayer();
            AbandonAudioFocus();
            DetachForeground();
            UpdateMediaSessionAndNotification(forceNotify: true);
            NotifyUiChanged();
        }

        private void ScheduleHeartbeat()
        {
            CancelHeartbeat();
            if (_serviceHandler == null) return;

            _heartbeatRunnable = () =>
            {
                _ = SendHeartbeatOnceAsync();
                _serviceHandler?.PostDelayed(_heartbeatRunnable!, HeartbeatIntervalMs);
            };
            _serviceHandler.PostDelayed(_heartbeatRunnable, HeartbeatIntervalMs);
        }

        private void CancelHeartbeat()
        {
            if (_heartbeatRunnable != null)
            {
                _serviceHandler?.RemoveCallbacks(_heartbeatRunnable);
                _heartbeatRunnable = null;
            }
        }

        private async Task SendHeartbeatOnceAsync()
        {
            string serverUrl = _serverUrl;
            string deviceId = _deviceId;
            if (string.IsNullOrEmpty(serverUrl) || string.IsNullOrEmpty(deviceId)) return;

            try
            {
                string json;
                using (var ms = new MemoryStream())
                {
                    using (var w = new Utf8JsonWriter(ms))
                    {
                        w.WriteStartObject();
                        w.WriteString("deviceId", deviceId);
                        w.WriteEndObject();
                    }
                    json = System.Text.Encoding.UTF8.GetString(ms.ToArray());
                }

                using var req = new HttpRequestMessage(HttpMethod.Post, $"{serverUrl}/api/device/heartbeat")
                {
                    Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                };
                WaveStreamCrypto.AttachClientHeaders(req, deviceId, _streamToken, WaveStreamCrypto.CurrentSession?.SessionId);
                using var _ = await _http.SendAsync(req).ConfigureAwait(false);
            }
            catch
            {
                // best-effort heartbeat
            }
        }

        private void CancelPendingLoads()
        {
            Interlocked.Increment(ref _playGeneration);
            var cts = Interlocked.Exchange(ref _loadCts, null);
            if (cts != null)
            {
                try { cts.Cancel(); } catch { }
            }
        }

        private void CancelPreload()
        {
            Interlocked.Increment(ref _preloadGeneration);
            var cts = Interlocked.Exchange(ref _preloadCts, null);
            if (cts != null)
            {
                try { cts.Cancel(); } catch { }
            }
        }

        private void ScheduleIdleReleaseTimer()
        {
            CancelIdleReleaseTimer();
            if (_serviceHandler == null) return;

            _idleReleaseRunnable = () =>
            {
                if (_player != null && !IsPlaying && !_isBuffering)
                {
                    if (_isPrepared)
                    {
                        _savedPositionMs = PositionMs;
                        _lastDurationMs = DurationMs;
                    }
                    _isPrepared = false;
                    ReleaseNextPlayer();
                    ReleasePlayer();
                    AbandonAudioFocus();
                    DetachForeground();
                }
            };
            _serviceHandler.PostDelayed(_idleReleaseRunnable, IdleReleaseDelayMs);
        }

        private void CancelIdleReleaseTimer()
        {
            if (_idleReleaseRunnable != null)
            {
                _serviceHandler?.RemoveCallbacks(_idleReleaseRunnable);
                _idleReleaseRunnable = null;
            }
        }

        private void ScheduleBufferingTimeout()
        {
            CancelBufferingTimeout();
            if (_serviceHandler == null) return;

            _bufferingTimeoutRunnable = () =>
            {
                if (_isBuffering && !_isPrepared)
                {
                    _isBuffering = false;
                    _lastError = "Тайм-аут буферизации потока";
                    CancelPendingLoads();
                    ReleasePlayer();
                    AbandonAudioFocus();
                    DetachForeground();
                    UpdateMediaSessionAndNotification(forceNotify: true);
                    NotifyUiChanged();
                }
            };
            _serviceHandler.PostDelayed(_bufferingTimeoutRunnable, BufferingTimeoutMs);
        }

        private void CancelBufferingTimeout()
        {
            if (_bufferingTimeoutRunnable != null)
            {
                _serviceHandler?.RemoveCallbacks(_bufferingTimeoutRunnable);
                _bufferingTimeoutRunnable = null;
            }
        }

        private bool RequestAudioFocus()
        {
            if (_audioManager == null) return true;
            if (_hasAudioFocus) return true;

            AudioFocusRequest result;
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
#pragma warning disable CA1416
                _focusRequest ??= new AudioFocusRequestClass.Builder(AudioFocus.Gain)
                    .SetAudioAttributes(new AudioAttributes.Builder()
                        .SetUsage(AudioUsageKind.Media)!
                        .SetContentType(AudioContentType.Music)!
                        .Build()!)!
                    .SetOnAudioFocusChangeListener(this)!
                    .Build();

                result = _audioManager.RequestAudioFocus(_focusRequest!);
#pragma warning restore CA1416
            }
            else
            {
#pragma warning disable CS0618, CA1422
                result = _audioManager.RequestAudioFocus(this, Android.Media.Stream.Music, AudioFocus.Gain);
#pragma warning restore CS0618, CA1422
            }

            _hasAudioFocus = result == AudioFocusRequest.Granted;
            return _hasAudioFocus;
        }

        private void AbandonAudioFocus()
        {
            if (_audioManager == null || !_hasAudioFocus) return;
            try
            {
                if (Build.VERSION.SdkInt >= BuildVersionCodes.O && _focusRequest != null)
                {
#pragma warning disable CA1416
                    _audioManager.AbandonAudioFocusRequest(_focusRequest);
#pragma warning restore CA1416
                }
                else
                {
#pragma warning disable CS0618, CA1422
                    _audioManager.AbandonAudioFocus(this);
#pragma warning restore CS0618, CA1422
                }
            }
            catch { }
            _hasAudioFocus = false;
        }

        private int PickRandomIndex(int excludeIndex)
        {
            if (_playlist.Count <= 1) return 0;
            int next;
            do
            {
                next = _rng.Next(0, _playlist.Count);
            } while (next == excludeIndex);
            return next;
        }

        private void EnsureChannelAndSession()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
#pragma warning disable CA1416
                if (_nm?.GetNotificationChannel(ChannelId) == null)
                {
                    var channel = new NotificationChannel(ChannelId, "Воспроизведение Wave", NotificationImportance.Low)
                    {
                        Description = "Управление плеером в шторке и Magic Capsule",
                        LockscreenVisibility = NotificationVisibility.Public
                    };
                    channel.SetShowBadge(false);
                    _nm?.CreateNotificationChannel(channel);
#pragma warning restore CA1416
                }
            }

            if (_mediaSession == null)
            {
                _mediaSession = new MediaSession(this, "WaveMediaSession");
                _mediaSession.SetCallback(new WaveMediaSessionCallback(this));
#pragma warning disable CS0618
                _mediaSession.SetFlags(MediaSessionFlags.HandlesMediaButtons | MediaSessionFlags.HandlesTransportControls);
#pragma warning restore CS0618
                _mediaSession.Active = true;
            }
        }

        private void InitNotificationCache()
        {
            var openIntent = new Intent(this, typeof(MainActivity));
            openIntent.AddFlags(ActivityFlags.SingleTop | ActivityFlags.ClearTop);
            _openPi = PendingIntent.GetActivity(this, 0, openIntent, GetImmutableFlags());

            _prevPi = CreateServicePendingIntent(ActionPrev, 1);
            _playPausePi = CreateServicePendingIntent(ActionPlayPause, 2);
            _nextPi = CreateServicePendingIntent(ActionNext, 3);
            _stopPi = CreateServicePendingIntent(ActionStop, 4);

            _prevAction = new Notification.Action.Builder(
                Android.Graphics.Drawables.Icon.CreateWithResource(this, Android.Resource.Drawable.IcMediaPrevious),
                "Назад",
                _prevPi).Build()!;

            _playAction = new Notification.Action.Builder(
                Android.Graphics.Drawables.Icon.CreateWithResource(this, Android.Resource.Drawable.IcMediaPlay),
                "Играть",
                _playPausePi).Build()!;

            _pauseAction = new Notification.Action.Builder(
                Android.Graphics.Drawables.Icon.CreateWithResource(this, Android.Resource.Drawable.IcMediaPause),
                "Пауза",
                _playPausePi).Build()!;

            _nextAction = new Notification.Action.Builder(
                Android.Graphics.Drawables.Icon.CreateWithResource(this, Android.Resource.Drawable.IcMediaNext),
                "Далее",
                _nextPi).Build()!;

            _mediaStyle = new Notification.MediaStyle();
            if (_mediaSession != null)
            {
                _mediaStyle.SetMediaSession(_mediaSession.SessionToken);
            }
            _mediaStyle.SetShowActionsInCompactView(0, 1, 2);
        }

        private void PromoteForeground()
        {
            var notification = BuildNotification();
            if (Build.VERSION.SdkInt >= BuildVersionCodes.Q)
            {
#pragma warning disable CA1416
                StartForeground(NotificationId, notification, Android.Content.PM.ForegroundService.TypeMediaPlayback);
#pragma warning restore CA1416
            }
            else
            {
                StartForeground(NotificationId, notification);
            }
        }

        private void DetachForeground()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.N)
            {
                StopForeground(StopForegroundFlags.Detach);
            }
            else
            {
#pragma warning disable CA1422
                StopForeground(false);
#pragma warning restore CA1422
            }
        }

        private void UpdateMediaSessionPlaybackStateOnly()
        {
            if (_mediaSession == null) return;

            PlaybackStateCode stateCode = _isBuffering
                ? PlaybackStateCode.Buffering
                : (IsPlaying ? PlaybackStateCode.Playing : PlaybackStateCode.Paused);

            const long actions =
                PlaybackState.ActionPlay |
                PlaybackState.ActionPause |
                PlaybackState.ActionPlayPause |
                PlaybackState.ActionSkipToNext |
                PlaybackState.ActionSkipToPrevious |
                PlaybackState.ActionSeekTo |
                PlaybackState.ActionStop;

            var state = new PlaybackState.Builder()
                .SetActions(actions)!
                .SetState(stateCode, PositionMs, IsPlaying ? 1.0f : 0.0f)!
                .Build();

            _mediaSession.SetPlaybackState(state);
        }

        private void UpdateMediaSessionAndNotification(bool forceNotify = false)
        {
            if (_mediaSession == null) return;

            var track = CurrentTrack;
            long durMs = DurationMs;

            if (track != null)
            {
                var meta = new MediaMetadata.Builder()
                    .PutString(MediaMetadata.MetadataKeyTitle, track.Title)!
                    .PutString(MediaMetadata.MetadataKeyArtist, track.Artist)!
                    .PutString(MediaMetadata.MetadataKeyAlbum, string.IsNullOrWhiteSpace(track.Folder) ? "Wave" : track.Folder)!
                    .PutLong(MediaMetadata.MetadataKeyDuration, durMs)!
                    .Build();
                _mediaSession.SetMetadata(meta);
            }

            UpdateMediaSessionPlaybackStateOnly();
            _mediaSession.Active = true;

            bool playing = IsPlaying;
            string tid = _currentTrackId;
            if (forceNotify || !_notifInitialized || _lastNotifTrackId != tid || _lastNotifPlaying != playing || _lastNotifBuffering != _isBuffering)
            {
                _notifInitialized = true;
                _lastNotifTrackId = tid;
                _lastNotifPlaying = playing;
                _lastNotifBuffering = _isBuffering;
                _nm?.Notify(NotificationId, BuildNotification());
            }
        }

        private Notification BuildNotification()
        {
            var track = CurrentTrack;
            string title = track?.Title ?? "Wave";
            string artist = _isBuffering
                ? $"Загрузка: {track?.Artist ?? "сервер"}"
                : (track?.Artist ?? "Готов к воспроизведению");

            bool ongoing = IsPlaying || _isBuffering;

#pragma warning disable CA1416, CA1422
            Notification.Builder builder = Build.VERSION.SdkInt >= BuildVersionCodes.O
                ? new Notification.Builder(this, ChannelId)
                : new Notification.Builder(this);
#pragma warning restore CA1416, CA1422

            builder
                .SetSmallIcon(Android.Resource.Drawable.IcMediaPlay)
                .SetContentTitle(title)
                .SetContentText(artist)
                .SetContentIntent(_openPi)
                .SetVisibility(NotificationVisibility.Public)
                .SetCategory(Notification.CategoryTransport)
                .SetOnlyAlertOnce(true)
                .SetOngoing(ongoing)
                .AddAction(_prevAction!)
                .AddAction(IsPlaying ? _pauseAction! : _playAction!)
                .AddAction(_nextAction!)
                .SetStyle(_mediaStyle);

            if (!ongoing && _stopPi != null)
            {
                builder.SetDeleteIntent(_stopPi);
            }

            return builder.Build()!;
        }

        private PendingIntent CreateServicePendingIntent(string action, int requestCode)
        {
            var intent = new Intent(this, typeof(WavePlaybackService));
            intent.SetAction(action);
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
#pragma warning disable CA1416
                return PendingIntent.GetForegroundService(this, requestCode, intent, GetImmutableFlags())!;
#pragma warning restore CA1416
            }
            return PendingIntent.GetService(this, requestCode, intent, GetImmutableFlags())!;
        }

        private static PendingIntentFlags GetImmutableFlags()
        {
            return Build.VERSION.SdkInt >= BuildVersionCodes.M
                ? PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable
                : PendingIntentFlags.UpdateCurrent;
        }

        private void BindWifiIfNeeded(string baseUrl)
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(23)) return;
            if (string.IsNullOrWhiteSpace(baseUrl) || !System.Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
            {
                UnbindNetwork();
                return;
            }

            string host = uri.Host;
            bool isLan = host.StartsWith("192.168.", StringComparison.Ordinal) ||
                         host.StartsWith("10.", StringComparison.Ordinal) ||
                         host.StartsWith("172.", StringComparison.Ordinal) ||
                         host.EndsWith(".local", StringComparison.OrdinalIgnoreCase);

            if (!isLan)
            {
                UnbindNetwork();
                return;
            }

            if (string.Equals(_boundWifiHost, host, StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                if (GetSystemService(ConnectivityService) is not Android.Net.ConnectivityManager cm) return;
#pragma warning disable CS0618, CA1422
                var networks = cm.GetAllNetworks();
#pragma warning restore CS0618, CA1422
                if (networks == null) return;

                foreach (var net in networks)
                {
                    var caps = cm.GetNetworkCapabilities(net);
                    if (caps != null && caps.HasTransport(Android.Net.TransportType.Wifi))
                    {
                        cm.BindProcessToNetwork(net);
                        _boundWifiHost = host;
                        break;
                    }
                }
            }
            catch { }
        }

        private void UnbindNetwork()
        {
            if (string.IsNullOrEmpty(_boundWifiHost) || !OperatingSystem.IsAndroidVersionAtLeast(23)) return;
            try
            {
                if (GetSystemService(ConnectivityService) is Android.Net.ConnectivityManager cm)
                {
                    cm.BindProcessToNetwork(null);
                }
            }
            catch { }
            _boundWifiHost = "";
        }

        private void RegisterNoisyReceiver()
        {
            if (_noisyRegistered || _noisyReceiver == null) return;
            try
            {
                var filter = new IntentFilter(AudioManager.ActionAudioBecomingNoisy);
                if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
                {
#pragma warning disable CA1416
                    RegisterReceiver(_noisyReceiver, filter, ReceiverFlags.NotExported);
#pragma warning restore CA1416
                }
                else
                {
                    RegisterReceiver(_noisyReceiver, filter);
                }
                _noisyRegistered = true;
            }
            catch { }
        }

        private void NotifyUiChanged() => StateChanged?.Invoke();

        private void ReleasePlayer()
        {
            var p = _player;
            var ds = _playerDataSource;
            _player = null;
            _playerDataSource = null;

            if (p == null && ds == null) return;
            ds?.RequestClose();
            _ = Task.Run(() => DisposeMediaPlayerInstance(p, ds));
        }

        private void ReleaseNextPlayer()
        {
            var cur = _player;
            if (cur != null && _nextPlayerChained)
            {
                try { cur.SetNextMediaPlayer(null); } catch { }
            }
            _nextPlayerChained = false;
            _nextPlayerPrepared = false;
            _nextTrack = null;

            var p = _nextPlayer;
            var ds = _nextDataSource;
            _nextPlayer = null;
            _nextDataSource = null;

            if (p == null && ds == null) return;
            ds?.RequestClose();
            _ = Task.Run(() => DisposeMediaPlayerInstance(p, ds));
        }

        private static void DisposeDataSourceOnlyAsync(EncryptedStreamDataSource? ds)
        {
            if (ds == null) return;
            ds.RequestClose();
            _ = Task.Run(() =>
            {
                try { ds.WaitForReadsToFinish(300); } catch { }
                try { ds.Close(); } catch { }
                try { ds.Dispose(); } catch { }
            });
        }

        private static void DisposeMediaPlayerInstance(MediaPlayer? player, EncryptedStreamDataSource? dataSource)
        {
            try { dataSource?.RequestClose(); } catch { }

            if (player != null)
            {
                try { player.Reset(); } catch { }
                try { player.Release(); } catch { }
                try { player.Dispose(); } catch { }
            }

            if (dataSource != null)
            {
                try { dataSource.WaitForReadsToFinish(400); } catch { }
                try { dataSource.Close(); } catch { }
                try { dataSource.Dispose(); } catch { }
            }
        }

        public override void OnDestroy()
        {
            CancelIdleReleaseTimer();
            CancelBufferingTimeout();
            CancelPendingLoads();
            CancelPreload();
            CancelHeartbeat();

            ReleaseNextPlayer();
            ReleasePlayer();
            _audioEffects.Dispose();
            AbandonAudioFocus();
            UnbindNetwork();

            if (_noisyRegistered && _noisyReceiver != null)
            {
                try { UnregisterReceiver(_noisyReceiver); } catch { }
                _noisyRegistered = false;
            }

            if (_mediaSession != null)
            {
                _mediaSession.Active = false;
                _mediaSession.Release();
                _mediaSession.Dispose();
                _mediaSession = null;
            }
            base.OnDestroy();
        }
    }
}