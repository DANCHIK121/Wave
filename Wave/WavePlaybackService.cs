using Android.App;
using Android.Content;
using Android.Media;
using Android.Media.Session;
using Android.OS;
using System;
using System.Collections.Generic;

namespace Wave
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

    [Service(
        Exported = false,
        ForegroundServiceType = Android.Content.PM.ForegroundService.TypeMediaPlayback)]
    public class WavePlaybackService : Service
    {
        public const string ActionPrev = "wave.action.PREV";
        public const string ActionPlayPause = "wave.action.PLAY_PAUSE";
        public const string ActionNext = "wave.action.NEXT";
        public const string ActionStop = "wave.action.STOP";

        private const string ChannelId = "wave_media_playback";
        private const int NotificationId = 4101;

        private readonly List<StreamTrack> _playlist = new();
        private readonly Random _rng = new();
        private WaveServiceBinder? _binder;
        private MediaPlayer? _player;
        private MediaSession? _mediaSession;

        private string _serverUrl = "";
        private string _currentTrackId = "";
        private int _currentIndex = -1;
        private bool _isPrepared;
        private bool _isBuffering;
        private bool _isShuffle;
        private RepeatMode _repeatMode = RepeatMode.Off;
        private string _lastError = "";

        public event Action? StateChanged;

        public StreamTrack? CurrentTrack =>
            _currentIndex >= 0 && _currentIndex < _playlist.Count ? _playlist[_currentIndex] : null;

        public string CurrentTrackId => _currentTrackId;
        public bool IsPlaying => _player != null && _isPrepared && _player.IsPlaying;
        public bool IsPrepared => _isPrepared;
        public bool IsBuffering => _isBuffering;
        public int PositionMs => _player != null && _isPrepared ? _player.CurrentPosition : 0;
        public int DurationMs => _player != null && _isPrepared ? Math.Max(_player.Duration, 0) : 0;
        public string LastError => _lastError;

        public override void OnCreate()
        {
            base.OnCreate();
            _binder = new WaveServiceBinder(this);
            EnsureChannelAndSession();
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
                    break;
            }

            return StartCommandResult.Sticky;
        }

        public override void OnTaskRemoved(Intent? rootIntent)
        {
            // Если музыка не играет и приложение закрыли из недавних — останавливаем службу
            if (!IsPlaying && !_isBuffering)
            {
                StopPlaybackAndService();
            }
            base.OnTaskRemoved(rootIntent);
        }

        public void SetPlaylist(IList<StreamTrack> tracks, string serverUrl)
        {
            _serverUrl = serverUrl;
            _playlist.Clear();
            _playlist.AddRange(tracks);

            _currentIndex = string.IsNullOrEmpty(_currentTrackId)
                ? -1
                : _playlist.FindIndex(t => t.Id == _currentTrackId);

            NotifyUiChanged();
        }

        public void SetModes(bool isShuffle, RepeatMode repeatMode)
        {
            _isShuffle = isShuffle;
            _repeatMode = repeatMode;
        }

        public void PlayAt(int index)
        {
            if (index < 0 || index >= _playlist.Count) return;

            EnsureChannelAndSession();
            _currentIndex = index;
            var track = _playlist[index];
            _currentTrackId = track.Id;
            _isPrepared = false;
            _isBuffering = true;
            _lastError = "";

            ReleasePlayer();
            BindWifiIfNeeded(_serverUrl);

            _player = new MediaPlayer();
            _player.SetWakeMode(ApplicationContext, WakeLockFlags.Partial);
            _player.SetAudioAttributes(new AudioAttributes.Builder()
                .SetContentType(AudioContentType.Music)!
                .SetUsage(AudioUsageKind.Media)!
                .Build()!);

            _player.Prepared += (_, _) =>
            {
                _isPrepared = true;
                _isBuffering = false;
                _player.Start();
                UpdateMediaSessionAndNotification();
                NotifyUiChanged();
            };

            _player.Completion += (_, _) =>
            {
                PlayNext(fromAutoCompletion: true);
            };

            _player.Error += (_, e) =>
            {
                _isPrepared = false;
                _isBuffering = false;
                _lastError = $"Ошибка воспроизведения (код {e.What})";
                e.Handled = true;
                UpdateMediaSessionAndNotification();
                NotifyUiChanged();
            };

            try
            {
                _player.SetDataSource(track.StreamUrl);
                _player.PrepareAsync();
            }
            catch (Exception ex)
            {
                _isBuffering = false;
                _lastError = $"Не удалось запустить поток: {ex.Message}";
            }

            UpdateMediaSessionAndNotification();
            PromoteForeground();
            NotifyUiChanged();
        }

        public void TogglePlayPause()
        {
            if (_player == null)
            {
                if (_playlist.Count > 0) PlayAt(_currentIndex >= 0 ? _currentIndex : 0);
                return;
            }
            if (!_isPrepared) return;

            if (_player.IsPlaying) PausePlayback();
            else ResumeOrPlayFirst();
        }

        public void ResumeOrPlayFirst()
        {
            if (_player == null)
            {
                if (_playlist.Count > 0) PlayAt(_currentIndex >= 0 ? _currentIndex : 0);
                return;
            }
            if (!_isPrepared) return;

            if (!_player.IsPlaying)
            {
                _player.Start();
                PromoteForeground();
                UpdateMediaSessionAndNotification();
                NotifyUiChanged();
            }
        }

        public void PausePlayback()
        {
            if (_player != null && _isPrepared && _player.IsPlaying)
            {
                _player.Pause();
                UpdateMediaSessionAndNotification();
                NotifyUiChanged();
            }
        }

        public void PlayPrevious()
        {
            if (_playlist.Count == 0) return;
            if (_isShuffle && _playlist.Count > 1)
            {
                PlayAt(PickRandomIndex(_currentIndex));
                return;
            }
            int prev = _currentIndex <= 0 ? _playlist.Count - 1 : _currentIndex - 1;
            PlayAt(prev);
        }

        public void PlayNext(bool fromAutoCompletion)
        {
            if (_playlist.Count == 0) return;

            if (fromAutoCompletion && _repeatMode == RepeatMode.One && _currentIndex >= 0 && _currentIndex < _playlist.Count)
            {
                PlayAt(_currentIndex);
                return;
            }

            if (_isShuffle)
            {
                if (_playlist.Count == 1)
                {
                    if (!fromAutoCompletion || _repeatMode != RepeatMode.Off) PlayAt(0);
                    else StopAfterEnd();
                    return;
                }
                PlayAt(PickRandomIndex(_currentIndex));
                return;
            }

            int next = _currentIndex + 1;
            if (next >= _playlist.Count)
            {
                if (fromAutoCompletion && _repeatMode == RepeatMode.Off)
                {
                    StopAfterEnd();
                    return;
                }
                next = 0;
            }
            PlayAt(next);
        }

        public void SeekTo(int ms)
        {
            if (_player != null && _isPrepared)
            {
                int clamped = Math.Clamp(ms, 0, Math.Max(_player.Duration, 0));
                _player.SeekTo(clamped);
                UpdateMediaSessionAndNotification();
                NotifyUiChanged();
            }
        }

        public void StopPlaybackAndService()
        {
            _isPrepared = false;
            _isBuffering = false;
            ReleasePlayer();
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

            StopSelf();
            NotifyUiChanged();
        }

        private void StopAfterEnd()
        {
            _isBuffering = false;
            if (_player != null && _isPrepared)
            {
                _player.SeekTo(0);
            }
            UpdateMediaSessionAndNotification();
            NotifyUiChanged();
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
                var nm = GetSystemService(NotificationService) as NotificationManager;
#pragma warning disable CA1416
                if (nm?.GetNotificationChannel(ChannelId) == null)
                {
                    var channel = new NotificationChannel(ChannelId, "Воспроизведение Wave", NotificationImportance.Low)
                    {
                        Description = "Управление плеером в шторке и Magic Capsule",
                        LockscreenVisibility = NotificationVisibility.Public
                    };
                    nm?.CreateNotificationChannel(channel);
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

        private void UpdateMediaSessionAndNotification()
        {
            if (_mediaSession == null) return;

            var track = CurrentTrack;
            long durMs = DurationMs;
            long posMs = PositionMs;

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

            PlaybackStateCode stateCode = _isBuffering
                ? PlaybackStateCode.Buffering
                : (IsPlaying ? PlaybackStateCode.Playing : PlaybackStateCode.Paused);

            long actions =
                PlaybackState.ActionPlay |
                PlaybackState.ActionPause |
                PlaybackState.ActionPlayPause |
                PlaybackState.ActionSkipToNext |
                PlaybackState.ActionSkipToPrevious |
                PlaybackState.ActionSeekTo |
                PlaybackState.ActionStop;

            var state = new PlaybackState.Builder()
                .SetActions(actions)!
                .SetState(stateCode, posMs, IsPlaying ? 1.0f : 0.0f)!
                .Build();

            _mediaSession.SetPlaybackState(state);
            _mediaSession.Active = true;

            var nm = GetSystemService(NotificationService) as NotificationManager;
            nm?.Notify(NotificationId, BuildNotification());
        }

        private Notification BuildNotification()
        {
            var openIntent = new Intent(this, typeof(MainActivity));
            openIntent.AddFlags(ActivityFlags.SingleTop | ActivityFlags.ClearTop);
            var openPi = PendingIntent.GetActivity(this, 0, openIntent, GetImmutableFlags());

            var prevPi = CreateServicePendingIntent(ActionPrev, 1);
            var playPausePi = CreateServicePendingIntent(ActionPlayPause, 2);
            var nextPi = CreateServicePendingIntent(ActionNext, 3);

            int playPauseIcon = IsPlaying
                ? Android.Resource.Drawable.IcMediaPause
                : Android.Resource.Drawable.IcMediaPlay;
            string playPauseLabel = IsPlaying ? "Пауза" : "Играть";

            var prevAction = new Notification.Action.Builder(
                Android.Graphics.Drawables.Icon.CreateWithResource(this, Android.Resource.Drawable.IcMediaPrevious),
                "Назад",
                prevPi).Build()!;

            var playAction = new Notification.Action.Builder(
                Android.Graphics.Drawables.Icon.CreateWithResource(this, playPauseIcon),
                playPauseLabel,
                playPausePi).Build()!;

            var nextAction = new Notification.Action.Builder(
                Android.Graphics.Drawables.Icon.CreateWithResource(this, Android.Resource.Drawable.IcMediaNext),
                "Далее",
                nextPi).Build()!;

            var style = new Notification.MediaStyle();
            if (_mediaSession != null)
            {
                style.SetMediaSession(_mediaSession.SessionToken);
            }
            style.SetShowActionsInCompactView(0, 1, 2);

            var track = CurrentTrack;
            string title = track?.Title ?? "Wave";
            string artist = _isBuffering
                ? $"Загрузка: {track?.Artist ?? "сервер"}"
                : (track?.Artist ?? "Готов к воспроизведению");

#pragma warning disable CA1416, CA1422
            Notification.Builder builder = Build.VERSION.SdkInt >= BuildVersionCodes.O
                ? new Notification.Builder(this, ChannelId)
                : new Notification.Builder(this);
#pragma warning restore CA1416, CA1422

            return builder
                .SetSmallIcon(Android.Resource.Drawable.IcMediaPlay)
                .SetContentTitle(title)
                .SetContentText(artist)
                .SetContentIntent(openPi)
                .SetVisibility(NotificationVisibility.Public)
                .SetCategory(Notification.CategoryTransport)
                .SetOnlyAlertOnce(true)
                .SetOngoing(IsPlaying || _isBuffering)
                .AddAction(prevAction)
                .AddAction(playAction)
                .AddAction(nextAction)
                .SetStyle(style)
                .Build()!;
        }

        private PendingIntent CreateServicePendingIntent(string action, int requestCode)
        {
            var intent = new Intent(this, typeof(WavePlaybackService));
            intent.SetAction(action);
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
            if (string.IsNullOrWhiteSpace(baseUrl)) return;
            if (!System.Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri)) return;
            string host = uri.Host;
            if (!host.StartsWith("192.168.", StringComparison.Ordinal) &&
                !host.StartsWith("10.", StringComparison.Ordinal) &&
                !host.StartsWith("172.", StringComparison.Ordinal))
            {
                return;
            }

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
                        break;
                    }
                }
            }
            catch { }
        }

        private void NotifyUiChanged()
        {
            StateChanged?.Invoke();
        }

        private void ReleasePlayer()
        {
            if (_player != null)
            {
                try
                {
                    if (_player.IsPlaying) _player.Stop();
                    _player.Reset();
                    _player.Release();
                }
                catch { }
                _player.Dispose();
                _player = null;
            }
        }

        public override void OnDestroy()
        {
            ReleasePlayer();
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