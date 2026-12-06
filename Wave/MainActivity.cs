using Android.App;
using Android.Content;
using Android.Content.Res;
using Android.Graphics;
using Android.OS;
using Android.Text;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Wave
{
    public enum RepeatMode
    {
        Off = 0,
        All = 1,
        One = 2
    }

    public sealed class StreamTrack
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Artist { get; set; } = "";
        public string Folder { get; set; } = "";
        public string StreamUrl { get; set; } = "";
    }

    public sealed class ArtistEntry
    {
        public string Name { get; set; } = "";
        public int Count { get; set; }
        public bool IsAllItem { get; set; }
    }

    internal sealed class WaveServiceConnection : Java.Lang.Object, IServiceConnection
    {
        private readonly Action<WavePlaybackService?> _onChanged;
        public WaveServiceConnection(Action<WavePlaybackService?> onChanged) => _onChanged = onChanged;

        public void OnServiceConnected(ComponentName? name, IBinder? service)
        {
            _onChanged((service as WaveServiceBinder)?.Service);
        }

        public void OnServiceDisconnected(ComponentName? name)
        {
            _onChanged(null);
        }
    }

    internal sealed class TrackListAdapter : BaseAdapter<StreamTrack>
    {
        private readonly Context _context;
        private readonly IList<StreamTrack> _items;
        private readonly float _density;
        private string _activeTrackId = "";

        private static readonly Color TitleDefaultColor = Color.Rgb(255, 255, 255);
        private static readonly Color TitleActiveColor = Color.Rgb(255, 204, 0);
        private static readonly Color SubtitleColor = Color.Rgb(180, 180, 192);
        private static readonly Color ActiveRowBg = Color.Rgb(28, 28, 38);

        public TrackListAdapter(Context context, IList<StreamTrack> items, float density)
        {
            _context = context;
            _items = items;
            _density = density;
        }

        public void SetActiveTrackId(string trackId)
        {
            _activeTrackId = trackId;
            NotifyDataSetChanged();
        }

        public override StreamTrack this[int position] => _items[position];
        public override int Count => _items.Count;
        public override long GetItemId(int position) => position;

        public override View GetView(int position, View? convertView, ViewGroup? parent)
        {
            LinearLayout row;
            TextView txtTitle;
            TextView txtSub;

            if (convertView is LinearLayout existing && existing.ChildCount >= 2)
            {
                row = existing;
                txtTitle = (TextView)existing.GetChildAt(0)!;
                txtSub = (TextView)existing.GetChildAt(1)!;
            }
            else
            {
                row = new LinearLayout(_context)
                {
                    Orientation = Android.Widget.Orientation.Vertical
                };
                int padH = (int)(14 * _density);
                int padV = (int)(11 * _density);
                row.SetPadding(padH, padV, padH, padV);

                txtTitle = new TextView(_context) { TextSize = 15f };
                txtTitle.SetTypeface(null, TypefaceStyle.Bold);
                txtTitle.SetSingleLine(true);
                txtTitle.Ellipsize = TextUtils.TruncateAt.End;

                txtSub = new TextView(_context) { TextSize = 13f };
                txtSub.SetSingleLine(true);
                txtSub.Ellipsize = TextUtils.TruncateAt.End;
                txtSub.SetPadding(0, (int)(2 * _density), 0, 0);

                row.AddView(txtTitle);
                row.AddView(txtSub);
            }

            var item = _items[position];
            bool isActive = !string.IsNullOrEmpty(_activeTrackId) && item.Id == _activeTrackId;

            txtTitle.Text = item.Title;
            txtTitle.SetTextColor(isActive ? TitleActiveColor : TitleDefaultColor);

            string sub = string.IsNullOrWhiteSpace(item.Folder)
                ? item.Artist
                : $"{item.Artist}  •  {item.Folder}";
            txtSub.Text = sub;
            txtSub.SetTextColor(SubtitleColor);

            row.SetBackgroundColor(isActive ? ActiveRowBg : Color.Transparent);
            return row;
        }
    }

    internal sealed class ArtistListAdapter : BaseAdapter<ArtistEntry>
    {
        private readonly Context _context;
        private readonly IList<ArtistEntry> _items;
        private readonly float _density;
        private string _selectedArtist = "";

        private static readonly Color TextDefaultColor = Color.Rgb(240, 240, 245);
        private static readonly Color TextActiveColor = Color.Rgb(255, 204, 0);
        private static readonly Color CountColor = Color.Rgb(150, 150, 165);
        private static readonly Color ActiveRowBg = Color.Rgb(34, 34, 46);

        public ArtistListAdapter(Context context, IList<ArtistEntry> items, float density)
        {
            _context = context;
            _items = items;
            _density = density;
        }

        public void SetSelectedArtist(string artist)
        {
            _selectedArtist = artist;
            NotifyDataSetChanged();
        }

        public override ArtistEntry this[int position] => _items[position];
        public override int Count => _items.Count;
        public override long GetItemId(int position) => position;

        public override View GetView(int position, View? convertView, ViewGroup? parent)
        {
            LinearLayout row;
            TextView txtName;
            TextView txtCount;

            if (convertView is LinearLayout existing && existing.ChildCount >= 2)
            {
                row = existing;
                txtName = (TextView)existing.GetChildAt(0)!;
                txtCount = (TextView)existing.GetChildAt(1)!;
            }
            else
            {
                row = new LinearLayout(_context)
                {
                    Orientation = Android.Widget.Orientation.Horizontal
                };
                row.SetGravity(GravityFlags.CenterVertical);
                int padH = (int)(12 * _density);
                int padV = (int)(11 * _density);
                row.SetPadding(padH, padV, padH, padV);

                txtName = new TextView(_context)
                {
                    TextSize = 14f,
                    LayoutParameters = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
                };
                txtName.SetSingleLine(true);
                txtName.Ellipsize = TextUtils.TruncateAt.End;

                txtCount = new TextView(_context) { TextSize = 12f };
                txtCount.SetPadding((int)(8 * _density), 0, 0, 0);

                row.AddView(txtName);
                row.AddView(txtCount);
            }

            var item = _items[position];
            bool isSelected = item.IsAllItem
                ? string.IsNullOrEmpty(_selectedArtist)
                : string.Equals(item.Name, _selectedArtist, StringComparison.OrdinalIgnoreCase);

            txtName.Text = item.IsAllItem ? "Все артисты" : item.Name;
            txtName.SetTypeface(null, isSelected ? TypefaceStyle.Bold : TypefaceStyle.Normal);
            txtName.SetTextColor(isSelected ? TextActiveColor : TextDefaultColor);

            txtCount.Text = item.Count.ToString();
            txtCount.SetTextColor(CountColor);

            row.SetBackgroundColor(isSelected ? ActiveRowBg : Color.Transparent);
            return row;
        }
    }

    internal sealed class SystemBarInsetsListener : Java.Lang.Object, View.IOnApplyWindowInsetsListener
    {
        private readonly View _target;
        private readonly bool _applyTop;
        private readonly bool _applyBottom;
        private readonly int _baseTop;
        private readonly int _baseBottom;
        private readonly int _extraTopPx;
        private readonly int _extraBottomPx;

        public SystemBarInsetsListener(View target, bool applyTop, bool applyBottom, int extraTopPx = 0, int extraBottomPx = 0)
        {
            _target = target;
            _applyTop = applyTop;
            _applyBottom = applyBottom;
            _baseTop = target.PaddingTop;
            _baseBottom = target.PaddingBottom;
            _extraTopPx = extraTopPx;
            _extraBottomPx = extraBottomPx;
        }

        public WindowInsets OnApplyWindowInsets(View? v, WindowInsets? insets)
        {
            if (insets == null) return insets!;

            int sysTop = 0;
            int sysBottom = 0;

            if (OperatingSystem.IsAndroidVersionAtLeast(30))
            {
                var bars = insets.GetInsets(WindowInsets.Type.SystemBars());
                sysTop = bars.Top;
                sysBottom = bars.Bottom;
            }
            else
            {
#pragma warning disable CS0618
                sysTop = insets.SystemWindowInsetTop;
                sysBottom = insets.SystemWindowInsetBottom;
#pragma warning restore CS0618
            }

            int newTop = _applyTop ? _baseTop + sysTop + _extraTopPx : _target.PaddingTop;
            int newBottom = _applyBottom ? _baseBottom + sysBottom + _extraBottomPx : _target.PaddingBottom;

            _target.SetPadding(_target.PaddingLeft, newTop, _target.PaddingRight, newBottom);
            return insets;
        }
    }

    [Activity(
        Label = "@string/app_name",
        MainLauncher = true,
        LaunchMode = Android.Content.PM.LaunchMode.SingleTop,
        Theme = "@android:style/Theme.Material.NoActionBar",
        WindowSoftInputMode = SoftInput.AdjustResize)]
    public class MainActivity : Activity
    {
        private const string PrefsName = "wave_server_prefs";
        private const string KeyServerUrl = "server_url";
        private const string KeyAutoConnect = "auto_connect";
        private const string KeyShuffle = "shuffle_enabled";
        private const string KeyRepeat = "repeat_mode";

        private const string LocalNetworkPermission = "android.permission.ACCESS_LOCAL_NETWORK";
        private const string PostNotificationsPermission = "android.permission.POST_NOTIFICATIONS";
        private const int ReqLocalNetwork = 1001;
        private const int ReqNotifications = 1002;

        private static readonly HttpClient Http = new HttpClient(new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(8),
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        })
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private static readonly Color AccentColor = Color.Rgb(255, 204, 0);
        private static readonly Color DarkBtnColor = Color.Rgb(37, 37, 48);
        private static readonly Color DarkTextColor = Color.Rgb(18, 18, 20);
        private static readonly Color LightTextColor = Color.Rgb(212, 212, 216);

        private Button _btnMenu = null!;
        private TextView _txtHeaderTitle = null!;
        private Button _btnRefresh = null!;
        private LinearLayout _tabPlayer = null!;
        private ScrollView _tabSettings = null!;

        private FrameLayout _drawerOverlay = null!;
        private View _drawerScrim = null!;
        private LinearLayout _drawerPanel = null!;
        private Button _btnCloseDrawer = null!;
        private EditText _edtDrawerArtist = null!;
        private Button _btnDrawerFindArtist = null!;
        private Button _btnDrawerResetArtist = null!;
        private ListView _listArtists = null!;
        private Button _btnDrawerPlayer = null!;
        private Button _btnDrawerSettings = null!;
        private bool _isDrawerOpen;
        private float _density = 3f;

        private EditText _edtQuery = null!;
        private Button _btnSearch = null!;
        private TextView _txtStatus = null!;
        private ListView _listTracks = null!;
        private TextView _txtNowTitle = null!;
        private TextView _txtNowArtist = null!;
        private SeekBar _seekBar = null!;
        private TextView _txtTime = null!;
        private Button _btnShuffle = null!;
        private Button _btnRepeat = null!;
        private Button _btnPrev = null!;
        private Button _btnPlayPause = null!;
        private Button _btnNext = null!;

        private EditText _edtServerUrl = null!;
        private CheckBox _chkAutoConnect = null!;
        private Button _btnSaveConnect = null!;
        private Button _btnUseAdbLocal = null!;
        private TextView _txtSettingsStatus = null!;
        private Button _btnBackToPlayer = null!;

        private readonly List<StreamTrack> _allTracks = new();
        private readonly List<StreamTrack> _visibleTracks = new();
        private readonly List<ArtistEntry> _allArtists = new();
        private readonly List<ArtistEntry> _visibleArtists = new();

        private TrackListAdapter _trackAdapter = null!;
        private ArtistListAdapter _artistAdapter = null!;

        private WavePlaybackService? _service;
        private WaveServiceConnection? _serviceConn;
        private bool _isBound;

        private Handler? _handler;
        private Action? _progressRunnable;

        private string _activeServerUrl = "";
        private string _pendingConnectUrl = "";
        private bool _pendingSwitchToPlayer;
        private int _pendingPlayIndex = -1;
        private string _selectedArtist = "";
        private bool _artistExactMatch;
        private bool _isUserSeeking;
        private bool _isShuffle;
        private RepeatMode _repeatMode = RepeatMode.Off;

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);

            var headerBar = FindViewById<LinearLayout>(Resource.Id.headerBar)!;
            var playerBar = FindViewById<LinearLayout>(Resource.Id.playerBar)!;

            _btnMenu = FindViewById<Button>(Resource.Id.btnMenu)!;
            _txtHeaderTitle = FindViewById<TextView>(Resource.Id.txtHeaderTitle)!;
            _btnRefresh = FindViewById<Button>(Resource.Id.btnRefresh)!;
            _tabPlayer = FindViewById<LinearLayout>(Resource.Id.tabPlayer)!;
            _tabSettings = FindViewById<ScrollView>(Resource.Id.tabSettings)!;

            _drawerOverlay = FindViewById<FrameLayout>(Resource.Id.drawerOverlay)!;
            _drawerScrim = FindViewById<View>(Resource.Id.drawerScrim)!;
            _drawerPanel = FindViewById<LinearLayout>(Resource.Id.drawerPanel)!;
            _btnCloseDrawer = FindViewById<Button>(Resource.Id.btnCloseDrawer)!;
            _edtDrawerArtist = FindViewById<EditText>(Resource.Id.edtDrawerArtist)!;
            _btnDrawerFindArtist = FindViewById<Button>(Resource.Id.btnDrawerFindArtist)!;
            _btnDrawerResetArtist = FindViewById<Button>(Resource.Id.btnDrawerResetArtist)!;
            _listArtists = FindViewById<ListView>(Resource.Id.listArtists)!;
            _btnDrawerPlayer = FindViewById<Button>(Resource.Id.btnDrawerPlayer)!;
            _btnDrawerSettings = FindViewById<Button>(Resource.Id.btnDrawerSettings)!;

            _edtQuery = FindViewById<EditText>(Resource.Id.edtQuery)!;
            _btnSearch = FindViewById<Button>(Resource.Id.btnSearch)!;
            _txtStatus = FindViewById<TextView>(Resource.Id.txtStatus)!;
            _listTracks = FindViewById<ListView>(Resource.Id.listTracks)!;
            _txtNowTitle = FindViewById<TextView>(Resource.Id.txtNowTitle)!;
            _txtNowArtist = FindViewById<TextView>(Resource.Id.txtNowArtist)!;
            _seekBar = FindViewById<SeekBar>(Resource.Id.seekBar)!;
            _txtTime = FindViewById<TextView>(Resource.Id.txtTime)!;
            _btnShuffle = FindViewById<Button>(Resource.Id.btnShuffle)!;
            _btnRepeat = FindViewById<Button>(Resource.Id.btnRepeat)!;
            _btnPrev = FindViewById<Button>(Resource.Id.btnPrev)!;
            _btnPlayPause = FindViewById<Button>(Resource.Id.btnPlayPause)!;
            _btnNext = FindViewById<Button>(Resource.Id.btnNext)!;

            _edtServerUrl = FindViewById<EditText>(Resource.Id.edtServerUrl)!;
            _chkAutoConnect = FindViewById<CheckBox>(Resource.Id.chkAutoConnect)!;
            _btnSaveConnect = FindViewById<Button>(Resource.Id.btnSaveConnect)!;
            _btnUseAdbLocal = FindViewById<Button>(Resource.Id.btnUseAdbLocal)!;
            _txtSettingsStatus = FindViewById<TextView>(Resource.Id.txtSettingsStatus)!;
            _btnBackToPlayer = FindViewById<Button>(Resource.Id.btnBackToPlayer)!;

            _density = Resources?.DisplayMetrics?.Density ?? 3f;
            headerBar.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(headerBar, applyTop: true, applyBottom: false));
            playerBar.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(playerBar, applyTop: false, applyBottom: true, extraBottomPx: (int)(12 * _density)));
            _tabSettings.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_tabSettings, applyTop: false, applyBottom: true, extraBottomPx: (int)(12 * _density)));
            _drawerPanel.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_drawerPanel, applyTop: true, applyBottom: true, extraBottomPx: (int)(12 * _density)));

            _trackAdapter = new TrackListAdapter(this, _visibleTracks, _density);
            _listTracks.Adapter = _trackAdapter;

            _artistAdapter = new ArtistListAdapter(this, _visibleArtists, _density);
            _listArtists.Adapter = _artistAdapter;

            _handler = new Handler(Looper.MainLooper!);

            // Запрашиваем разрешение на уведомления для работы Magic Capsule / Dynamic Island
            if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu &&
                CheckSelfPermission(PostNotificationsPermission) != Android.Content.PM.Permission.Granted)
            {
                RequestPermissions(new[] { PostNotificationsPermission }, ReqNotifications);
            }

            BindToPlaybackService();

            _btnMenu.Click += (_, _) =>
            {
                if (_isDrawerOpen) CloseDrawer();
                else OpenDrawer();
            };
            _btnCloseDrawer.Click += (_, _) => CloseDrawer();
            _drawerScrim.Click += (_, _) => CloseDrawer();

            _edtDrawerArtist.TextChanged += (_, _) => RefreshArtistListFilter();
            _edtDrawerArtist.EditorAction += (_, e) =>
            {
                if (e.ActionId == ImeAction.Search || e.ActionId == ImeAction.Done)
                {
                    SelectArtistFromSearchInput();
                    e.Handled = true;
                }
                else
                {
                    e.Handled = false;
                }
            };

            _btnDrawerFindArtist.Click += (_, _) => SelectArtistFromSearchInput();

            _btnDrawerResetArtist.Click += (_, _) =>
            {
                _selectedArtist = "";
                _artistExactMatch = false;
                _edtDrawerArtist.Text = "";
                _artistAdapter.SetSelectedArtist("");
                RefreshArtistListFilter();
                ApplyFilter();
                ShowPlayerTab();
                CloseDrawer();
            };

            _listArtists.ItemClick += (_, e) =>
            {
                if (e.Position < 0 || e.Position >= _visibleArtists.Count) return;
                var entry = _visibleArtists[e.Position];
                if (entry.IsAllItem)
                {
                    _selectedArtist = "";
                    _artistExactMatch = false;
                }
                else
                {
                    _selectedArtist = entry.Name;
                    _artistExactMatch = true;
                }
                _artistAdapter.SetSelectedArtist(_selectedArtist);
                ApplyFilter();
                ShowPlayerTab();
                CloseDrawer();
            };

            _btnDrawerPlayer.Click += (_, _) =>
            {
                ShowPlayerTab();
                CloseDrawer();
            };

            _btnDrawerSettings.Click += (_, _) =>
            {
                ShowSettingsTab();
                CloseDrawer();
            };

            _btnBackToPlayer.Click += (_, _) => ShowPlayerTab();
            _btnRefresh.Click += async (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(_activeServerUrl))
                {
                    ShowSettingsTab();
                    return;
                }
                await StartConnectFlowAsync(_activeServerUrl, switchToPlayerOnSuccess: false);
            };

            _btnUseAdbLocal.Click += (_, _) =>
            {
                _edtServerUrl.Text = "http://127.0.0.1:8080";
            };

            _btnSaveConnect.Click += async (_, _) =>
            {
                string raw = (_edtServerUrl.Text ?? "").Trim();
                if (string.IsNullOrWhiteSpace(raw))
                {
                    _txtSettingsStatus.Text = "Введите адрес сервера, например https://wave.cloudpub.ru/";
                    return;
                }

                string normalized = NormalizeServerUrl(raw);
                _edtServerUrl.Text = normalized;
                SaveServerSettings(normalized, _chkAutoConnect.Checked);
                _activeServerUrl = normalized;

                await StartConnectFlowAsync(normalized, switchToPlayerOnSuccess: true);
            };

            _btnSearch.Click += (_, _) => ApplyFilter();
            _edtQuery.TextChanged += (_, _) => ApplyFilter();
            _edtQuery.EditorAction += (_, e) =>
            {
                if (e.ActionId == ImeAction.Search || e.ActionId == ImeAction.Done)
                {
                    ApplyFilter();
                    e.Handled = true;
                }
                else
                {
                    e.Handled = false;
                }
            };

            _listTracks.ItemClick += (_, e) => StartTrackInForegroundService(e.Position);

            _btnShuffle.Click += (_, _) =>
            {
                _isShuffle = !_isShuffle;
                _service?.SetModes(_isShuffle, _repeatMode);
                SavePlaybackPreferences();
                UpdateModeButtons();
            };

            _btnRepeat.Click += (_, _) =>
            {
                _repeatMode = _repeatMode switch
                {
                    RepeatMode.Off => RepeatMode.All,
                    RepeatMode.All => RepeatMode.One,
                    _ => RepeatMode.Off
                };
                _service?.SetModes(_isShuffle, _repeatMode);
                SavePlaybackPreferences();
                UpdateModeButtons();
            };

            _btnPlayPause.Click += (_, _) =>
            {
                EnsureServiceStartedForControl();
                _service?.TogglePlayPause();
            };
            _btnPrev.Click += (_, _) =>
            {
                EnsureServiceStartedForControl();
                _service?.PlayPrevious();
            };
            _btnNext.Click += (_, _) =>
            {
                EnsureServiceStartedForControl();
                _service?.PlayNext(fromAutoCompletion: false);
            };

            _seekBar.StartTrackingTouch += (_, _) => _isUserSeeking = true;
            _seekBar.StopTrackingTouch += (_, _) =>
            {
                _isUserSeeking = false;
                _service?.SeekTo(_seekBar.Progress);
            };

            var prefs = GetSharedPreferences(PrefsName, FileCreationMode.Private);
            string savedUrl = prefs?.GetString(KeyServerUrl, string.Empty) ?? string.Empty;
            bool autoConnect = prefs?.GetBoolean(KeyAutoConnect, true) ?? true;
            _isShuffle = prefs?.GetBoolean(KeyShuffle, false) ?? false;
            int savedRepeat = prefs?.GetInt(KeyRepeat, 0) ?? 0;
            _repeatMode = Enum.IsDefined(typeof(RepeatMode), savedRepeat)
                ? (RepeatMode)savedRepeat
                : RepeatMode.Off;

            _chkAutoConnect.Checked = autoConnect;
            UpdateModeButtons();

            if (!string.IsNullOrWhiteSpace(savedUrl))
            {
                _activeServerUrl = NormalizeServerUrl(savedUrl);
                _edtServerUrl.Text = _activeServerUrl;
                ShowPlayerTab();

                if (autoConnect)
                {
                    _ = StartConnectFlowAsync(_activeServerUrl, switchToPlayerOnSuccess: false);
                }
                else
                {
                    _txtStatus.Text = $"Сохранён сервер: {_activeServerUrl}. Нажмите «Обновить».";
                    _txtSettingsStatus.Text = $"Сохранённый сервер: {_activeServerUrl}";
                }
            }
            else
            {
                _edtServerUrl.Text = "https://wave.cloudpub.ru/";
                _txtSettingsStatus.Text = "Введите адрес сервера и нажмите «Сохранить и подключиться».";
                ShowSettingsTab();
            }
        }

        private void BindToPlaybackService()
        {
            _serviceConn = new WaveServiceConnection(svc =>
            {
                if (_service != null)
                {
                    _service.StateChanged -= OnServiceStateChanged;
                }

                _service = svc;
                if (_service != null)
                {
                    _service.StateChanged += OnServiceStateChanged;
                    _service.SetModes(_isShuffle, _repeatMode);

                    if (_visibleTracks.Count > 0)
                    {
                        _service.SetPlaylist(_visibleTracks, _activeServerUrl);
                    }

                    if (_pendingPlayIndex >= 0)
                    {
                        int idx = _pendingPlayIndex;
                        _pendingPlayIndex = -1;
                        _service.PlayAt(idx);
                    }

                    SyncPlayerUiFromService();
                    StartProgressLoop();
                }
            });

            var intent = new Intent(this, typeof(WavePlaybackService));
            _isBound = BindService(intent, _serviceConn, Bind.AutoCreate);
        }

        private void EnsureServiceStartedForControl()
        {
            var intent = new Intent(this, typeof(WavePlaybackService));
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
#pragma warning disable CA1416
                StartForegroundService(intent);
#pragma warning restore CA1416
            }
            else
            {
                StartService(intent);
            }
        }

        private void StartTrackInForegroundService(int index)
        {
            if (index < 0 || index >= _visibleTracks.Count) return;

            EnsureServiceStartedForControl();

            if (_service == null)
            {
                _pendingPlayIndex = index;
                return;
            }

            _service.SetPlaylist(_visibleTracks, _activeServerUrl);
            _service.SetModes(_isShuffle, _repeatMode);
            _service.PlayAt(index);
        }

        private void OnServiceStateChanged()
        {
            RunOnUiThread(SyncPlayerUiFromService);
        }

        private void SyncPlayerUiFromService()
        {
            if (_service == null) return;

            var track = _service.CurrentTrack;
            if (track != null)
            {
                _txtNowTitle.Text = track.Title;
                _txtNowArtist.Text = track.Artist;
            }
            else
            {
                _txtNowTitle.Text = "Трек не выбран";
                _txtNowArtist.Text = "Подключите сервер в настройках";
            }

            _trackAdapter.SetActiveTrackId(_service.CurrentTrackId);

            if (_service.IsBuffering)
            {
                _btnPlayPause.Text = "Загрузка...";
            }
            else
            {
                _btnPlayPause.Text = _service.IsPlaying ? "Пауза" : "Играть";
            }

            if (!string.IsNullOrEmpty(_service.LastError))
            {
                _txtStatus.Text = _service.LastError;
            }

            int dur = _service.DurationMs;
            int pos = _service.PositionMs;
            _seekBar.Max = Math.Max(dur, 1);
            if (!_isUserSeeking)
            {
                _seekBar.Progress = pos;
            }
            _txtTime.Text = $"{FormatMs(pos)} / {FormatMs(dur)}";
        }

        private async Task StartConnectFlowAsync(string baseUrl, bool switchToPlayerOnSuccess)
        {
            int targetSdk = (int)(ApplicationInfo?.TargetSdkVersion ?? 0);
            if ((int)Build.VERSION.SdkInt >= 37 &&
                targetSdk >= 37 &&
                IsPrivateLanUrl(baseUrl) &&
                CheckSelfPermission(LocalNetworkPermission) != Android.Content.PM.Permission.Granted)
            {
                _pendingConnectUrl = baseUrl;
                _pendingSwitchToPlayer = switchToPlayerOnSuccess;
                _txtStatus.Text = "Разрешите доступ к локальной сети...";
                _txtSettingsStatus.Text = "Запрос разрешения на доступ к локальной сети...";
                RequestPermissions(new[] { LocalNetworkPermission }, ReqLocalNetwork);
                return;
            }

            await LoadServerTracksAsync(baseUrl, switchToPlayerOnSuccess);
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Android.Content.PM.Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == ReqLocalNetwork && !string.IsNullOrEmpty(_pendingConnectUrl))
            {
                string url = _pendingConnectUrl;
                bool sw = _pendingSwitchToPlayer;
                _pendingConnectUrl = "";
                _ = LoadServerTracksAsync(url, sw);
            }
        }

        private static bool IsPrivateLanUrl(string baseUrl)
        {
            if (!System.Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri)) return false;
            string host = uri.Host;
            return host.StartsWith("192.168.", StringComparison.Ordinal) ||
                   host.StartsWith("10.", StringComparison.Ordinal) ||
                   host.StartsWith("172.", StringComparison.Ordinal) ||
                   host.EndsWith(".local", StringComparison.OrdinalIgnoreCase);
        }

        private void TryBindWifiForLan(string baseUrl)
        {
            if (!IsPrivateLanUrl(baseUrl)) return;

            try
            {
                if (GetSystemService(ConnectivityService) is not Android.Net.ConnectivityManager cm) return;

#pragma warning disable CA1422
                var networks = cm.GetAllNetworks();
#pragma warning restore CA1422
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

        private void OpenDrawer()
        {
            _isDrawerOpen = true;
            _drawerOverlay.Visibility = ViewStates.Visible;
            float widthPx = _drawerPanel.Width > 0 ? _drawerPanel.Width : 290f * _density;
            _drawerPanel.TranslationX = -widthPx;
            _drawerPanel.Animate()?.TranslationX(0f)?.SetDuration(200)?.Start();
        }

        private void CloseDrawer()
        {
            _isDrawerOpen = false;
            float widthPx = _drawerPanel.Width > 0 ? _drawerPanel.Width : 290f * _density;
            _drawerPanel.Animate()?.TranslationX(-widthPx)?.SetDuration(180)?.Start();
            _handler?.PostDelayed(() =>
            {
                if (!_isDrawerOpen)
                {
                    _drawerOverlay.Visibility = ViewStates.Gone;
                }
            }, 190);
        }

        private void SelectArtistFromSearchInput()
        {
            string query = (_edtDrawerArtist.Text ?? "").Trim();
            _selectedArtist = query;
            _artistExactMatch = false;
            _artistAdapter.SetSelectedArtist(_selectedArtist);
            ApplyFilter();
            ShowPlayerTab();
            CloseDrawer();
        }

        private void ShowPlayerTab()
        {
            _tabPlayer.Visibility = ViewStates.Visible;
            _tabSettings.Visibility = ViewStates.Gone;
            _txtHeaderTitle.Text = string.IsNullOrEmpty(_selectedArtist) ? "Wave" : _selectedArtist;
            _btnRefresh.Visibility = ViewStates.Visible;
        }

        private void ShowSettingsTab()
        {
            _tabPlayer.Visibility = ViewStates.Gone;
            _tabSettings.Visibility = ViewStates.Visible;
            _txtHeaderTitle.Text = "Настройки";
            _btnRefresh.Visibility = ViewStates.Gone;
        }

        private void SaveServerSettings(string serverUrl, bool autoConnect)
        {
            var editor = GetSharedPreferences(PrefsName, FileCreationMode.Private)?.Edit();
            editor?.PutString(KeyServerUrl, serverUrl);
            editor?.PutBoolean(KeyAutoConnect, autoConnect);
            editor?.Apply();
        }

        private void SavePlaybackPreferences()
        {
            var editor = GetSharedPreferences(PrefsName, FileCreationMode.Private)?.Edit();
            editor?.PutBoolean(KeyShuffle, _isShuffle);
            editor?.PutInt(KeyRepeat, (int)_repeatMode);
            editor?.Apply();
        }

        private void UpdateModeButtons()
        {
            _btnShuffle.Text = _isShuffle ? "Перемеш.: Вкл" : "Перемеш.: Выкл";
            _btnShuffle.BackgroundTintList = ColorStateList.ValueOf(_isShuffle ? AccentColor : DarkBtnColor);
            _btnShuffle.SetTextColor(_isShuffle ? DarkTextColor : LightTextColor);

            bool repeatActive = _repeatMode != RepeatMode.Off;
            _btnRepeat.Text = _repeatMode switch
            {
                RepeatMode.All => "Повтор: Все",
                RepeatMode.One => "Повтор: 1 трек",
                _ => "Повтор: Выкл"
            };
            _btnRepeat.BackgroundTintList = ColorStateList.ValueOf(repeatActive ? AccentColor : DarkBtnColor);
            _btnRepeat.SetTextColor(repeatActive ? DarkTextColor : LightTextColor);
        }

        private static string NormalizeServerUrl(string raw)
        {
            string url = raw.Trim().TrimEnd('/');
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "http://" + url;
            }
            return url;
        }

        private async Task LoadServerTracksAsync(string baseUrl, bool switchToPlayerOnSuccess)
        {
            _btnSaveConnect.Enabled = false;
            _btnRefresh.Enabled = false;

            _txtStatus.Text = $"Подключение к {baseUrl}...";
            _txtSettingsStatus.Text = $"Проверка {baseUrl}/api/health...";

            TryBindWifiForLan(baseUrl);

            try
            {
                using (var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(6)))
                {
                    var healthResp = await Http.GetAsync($"{baseUrl}/api/health", cts.Token);
                    if (!healthResp.IsSuccessStatusCode)
                    {
                        string msg = $"Сервер ответил HTTP {(int)healthResp.StatusCode} на /api/health";
                        _txtStatus.Text = msg;
                        _txtSettingsStatus.Text = msg;
                        return;
                    }
                }

                string json = await Http.GetStringAsync($"{baseUrl}/api/downloaded");
                var loaded = ParseServerTracks(json, baseUrl);

                _allTracks.Clear();
                _allTracks.AddRange(loaded);

                RebuildArtistIndex();
                ApplyFilter();

                string okText = _allTracks.Count > 0
                    ? $"Сервер подключён: доступно {_allTracks.Count} треков"
                    : "Сервер подключён, но список треков на сервере пуст";

                _txtStatus.Text = okText;
                _txtSettingsStatus.Text = $"Успешно: {baseUrl}\n{okText}";

                if (switchToPlayerOnSuccess)
                {
                    ShowPlayerTab();
                }
            }
            catch (TaskCanceledException)
            {
                string err = $"Тайм-аут подключения к {baseUrl}. На Honor проверьте: Настройки -> Wi-Fi -> Wi-Fi+ (выкл) и Диспетчер -> Трафик -> Доступ в сеть -> Wave (Wi-Fi).";
                _txtStatus.Text = err;
                _txtSettingsStatus.Text = err;
            }
            catch (Exception ex)
            {
                string detail = ex.InnerException?.Message ?? ex.Message;
                string err = $"Ошибка подключения: {detail}";
                _txtStatus.Text = err;
                _txtSettingsStatus.Text = err;
            }
            finally
            {
                _btnSaveConnect.Enabled = true;
                _btnRefresh.Enabled = true;
            }
        }

        private void RebuildArtistIndex()
        {
            _allArtists.Clear();
            _allArtists.Add(new ArtistEntry
            {
                Name = "",
                Count = _allTracks.Count,
                IsAllItem = true
            });

            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var displayNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var t in _allTracks)
            {
                string artist = string.IsNullOrWhiteSpace(t.Artist) ? "Неизвестный исполнитель" : t.Artist.Trim();
                if (!counts.ContainsKey(artist))
                {
                    counts[artist] = 0;
                    displayNames[artist] = artist;
                }
                counts[artist]++;
            }

            var sorted = new List<ArtistEntry>();
            foreach (var kv in counts)
            {
                sorted.Add(new ArtistEntry
                {
                    Name = displayNames[kv.Key],
                    Count = kv.Value,
                    IsAllItem = false
                });
            }
            sorted.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            _allArtists.AddRange(sorted);

            RefreshArtistListFilter();
        }

        private void RefreshArtistListFilter()
        {
            string q = (_edtDrawerArtist.Text ?? "").Trim();
            _visibleArtists.Clear();

            foreach (var entry in _allArtists)
            {
                if (entry.IsAllItem || string.IsNullOrEmpty(q) ||
                    entry.Name.Contains(q, StringComparison.OrdinalIgnoreCase))
                {
                    _visibleArtists.Add(entry);
                }
            }

            _artistAdapter.NotifyDataSetChanged();
        }

        private void ApplyFilter()
        {
            string q = (_edtQuery.Text ?? "").Trim();
            _visibleTracks.Clear();

            foreach (var t in _allTracks)
            {
                bool matchesArtist = string.IsNullOrEmpty(_selectedArtist) ||
                    (_artistExactMatch
                        ? string.Equals(t.Artist, _selectedArtist, StringComparison.OrdinalIgnoreCase)
                        : t.Artist.Contains(_selectedArtist, StringComparison.OrdinalIgnoreCase));

                bool matchesQuery = string.IsNullOrEmpty(q) ||
                    t.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    t.Artist.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    t.Folder.Contains(q, StringComparison.OrdinalIgnoreCase);

                if (matchesArtist && matchesQuery)
                {
                    _visibleTracks.Add(t);
                }
            }

            _trackAdapter.SetActiveTrackId(_service?.CurrentTrackId ?? "");
            _service?.SetPlaylist(_visibleTracks, _activeServerUrl);

            if (_tabPlayer.Visibility == ViewStates.Visible)
            {
                _txtHeaderTitle.Text = string.IsNullOrEmpty(_selectedArtist) ? "Wave" : _selectedArtist;
            }

            if (_allTracks.Count > 0)
            {
                if (!string.IsNullOrEmpty(_selectedArtist) && !string.IsNullOrEmpty(q))
                {
                    _txtStatus.Text = $"Артист «{_selectedArtist}», фильтр «{q}»: {_visibleTracks.Count} треков";
                }
                else if (!string.IsNullOrEmpty(_selectedArtist))
                {
                    _txtStatus.Text = $"Артист «{_selectedArtist}»: {_visibleTracks.Count} треков";
                }
                else if (!string.IsNullOrEmpty(q))
                {
                    _txtStatus.Text = $"Найдено {_visibleTracks.Count} из {_allTracks.Count} треков";
                }
                else
                {
                    _txtStatus.Text = $"Сервер подключён: доступно {_allTracks.Count} треков";
                }
            }
        }

        private static List<StreamTrack> ParseServerTracks(string json, string baseUrl)
        {
            var result = new List<StreamTrack>();
            using var doc = JsonDocument.Parse(json);

            JsonElement listElem = doc.RootElement;
            if (listElem.ValueKind == JsonValueKind.Object)
            {
                if (listElem.TryGetProperty("tracks", out var t)) listElem = t;
                else if (listElem.TryGetProperty("data", out var d)) listElem = d;
            }

            if (listElem.ValueKind != JsonValueKind.Array) return result;

            foreach (var item in listElem.EnumerateArray())
            {
                string filename = GetStr(item, "filename", "");
                string fallbackTitle = string.IsNullOrEmpty(filename)
                    ? "Без названия"
                    : System.IO.Path.GetFileNameWithoutExtension(filename);

                string title = GetStr(item, "title", fallbackTitle);
                if (string.IsNullOrWhiteSpace(title)) title = fallbackTitle;

                string artist = GetStr(item, "artist", "Неизвестный исполнитель");
                if (string.IsNullOrWhiteSpace(artist)) artist = "Неизвестный исполнитель";

                string folder = GetStr(item, "folder", "");
                string relPath = GetStr(item, "relativePath", "");
                string directStream = GetStr(item, "streamUrl", "");
                string id = item.TryGetProperty("id", out var idEl)
                    ? idEl.ToString()
                    : (!string.IsNullOrEmpty(relPath) ? relPath : Guid.NewGuid().ToString());

                string streamUrl = "";
                if (!string.IsNullOrEmpty(directStream))
                {
                    streamUrl = directStream.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                        ? directStream
                        : $"{baseUrl}{(directStream.StartsWith("/") ? "" : "/")}{directStream}";
                }
                else if (!string.IsNullOrEmpty(relPath))
                {
                    streamUrl = $"{baseUrl}/api/local-stream?path={System.Uri.EscapeDataString(relPath)}";
                }

                if (!string.IsNullOrEmpty(streamUrl))
                {
                    result.Add(new StreamTrack
                    {
                        Id = id,
                        Title = title,
                        Artist = artist,
                        Folder = folder,
                        StreamUrl = streamUrl
                    });
                }
            }

            return result;
        }

        private static string GetStr(JsonElement el, string prop, string fallback)
        {
            if (el.TryGetProperty(prop, out var val) && val.ValueKind == JsonValueKind.String)
            {
                return val.GetString() ?? fallback;
            }
            return fallback;
        }

        private void StartProgressLoop()
        {
            StopProgressLoop();
            _progressRunnable = () =>
            {
                if (_service != null && _service.IsPrepared)
                {
                    int pos = _service.PositionMs;
                    int dur = _service.DurationMs;
                    _seekBar.Max = Math.Max(dur, 1);
                    if (!_isUserSeeking)
                    {
                        _seekBar.Progress = pos;
                    }
                    _txtTime.Text = $"{FormatMs(pos)} / {FormatMs(dur)}";
                }
                if (_progressRunnable != null)
                {
                    _handler?.PostDelayed(_progressRunnable, 500);
                }
            };
            _handler?.Post(_progressRunnable);
        }

        private void StopProgressLoop()
        {
            if (_progressRunnable != null)
            {
                _handler?.RemoveCallbacks(_progressRunnable);
                _progressRunnable = null;
            }
        }

        private static string FormatMs(int ms)
        {
            int totalSec = Math.Max(0, ms / 1000);
            int m = totalSec / 60;
            int s = totalSec % 60;
            return $"{m}:{s:D2}";
        }

        protected override void OnDestroy()
        {
            StopProgressLoop();
            if (_service != null)
            {
                _service.StateChanged -= OnServiceStateChanged;
            }
            if (_isBound && _serviceConn != null)
            {
                UnbindService(_serviceConn);
                _isBound = false;
            }
            base.OnDestroy();
        }
    }
}