using Android.OS;
using Android.Views;
using Android.Content;
using Android.Graphics;
using Android.Animation;
using Android.Content.Res;
using Android.Views.Animations;
using Android.Views.InputMethods;
using Android.Graphics.Drawables;

using System.Text.Json;

using Wave.Code;
using Wave.Code.TrackCode;
using Wave.Code.ArtistCode;
using Wave.Code.WaveService;
using Wave.Code.SystemBarCode;
using Wave.GeneralStructedClasses;

namespace Wave
{
    public enum RepeatMode
    {
        Off = 0,
        All = 1,
        One = 2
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
        private const string KeyIsLightTheme = "is_light_theme";
        private const string KeyGlassEnabled = "glass_enabled";

        private const string LocalNetworkPermission = "android.permission.ACCESS_LOCAL_NETWORK";
        private const string PostNotificationsPermission = "android.permission.POST_NOTIFICATIONS";
        private const int ReqLocalNetwork = 1001;
        private const int ReqNotifications = 1002;
        private const int SearchDebounceMs = 180;

        private static readonly HttpClient Http = new HttpClient(new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(5),
            PooledConnectionLifetime = TimeSpan.FromSeconds(45),
            PooledConnectionIdleTimeout = TimeSpan.FromSeconds(20),
            AutomaticDecompression = System.Net.DecompressionMethods.All,
            UseProxy = false
        })
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        private FrameLayout _rootFrame = null!;
        private LiquidBackdropView _backdrop = null!;
        private LiquidBackdropController _glassController = null!;
        private FrameLayout _mainContent = null!;
        private LinearLayout _topOverlay = null!;
        private LinearLayout _headerBar = null!;
        private LinearLayout _playerSearchSection = null!;
        private FrameLayout _playerDock = null!;
        private LinearLayout _playerBar = null!;
        private LinearLayout _settingsInner = null!;

        private Button _btnMenu = null!;
        private TextView _txtHeaderTitle = null!;
        private FrameLayout _tabPlayer = null!;
        private ScrollView _tabSettings = null!;

        private FrameLayout _drawerOverlay = null!;
        private View _drawerScrim = null!;
        private LinearLayout _drawerPanel = null!;
        private TextView _txtDrawerTitle = null!;
        private TextView _txtDrawerSubtitle = null!;
        private Button _btnCloseDrawer = null!;
        private EditText _edtDrawerArtist = null!;
        private Button _btnDrawerFindArtist = null!;
        private Button _btnDrawerResetArtist = null!;
        private ListView _listArtists = null!;
        private Button _btnDrawerPlayer = null!;
        private Button _btnDrawerSettings = null!;
        private DrawerAnimUpdateListener? _drawerAnimListener;
        private bool _isDrawerOpen;
        private float _density = 3f;

        private EditText _edtQuery = null!;
        private Button _btnSearch = null!;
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

        private TextView _txtSettingsHeading = null!;
        private TextView _txtSettingsDesc = null!;
        private TextView _txtThemeLabel = null!;
        private Button _btnThemeDark = null!;
        private Button _btnThemeLight = null!;
        private TextView _txtGlassLabel = null!;
        private Button _btnGlassOn = null!;
        private Button _btnGlassOff = null!;
        private TextView _txtServerUrlLabel = null!;
        private EditText _edtServerUrl = null!;
        private CheckBox _chkAutoConnect = null!;
        private Button _btnSaveConnect = null!;
        private Button _btnUseAdbLocal = null!;
        private TextView _txtSettingsStatus = null!;
        private Button _btnBackToPlayer = null!;

        private LiquidGlassDrawable _headerGlass = null!;
        private LiquidGlassDrawable _playerGlass = null!;
        private LiquidGlassDrawable _queryGlass = null!;
        private LiquidGlassDrawable _searchBtnGlass = null!;
        private LiquidGlassDrawable _drawerGlass = null!;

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
        private Action? _queryDebounceRunnable;
        private Action? _artistDebounceRunnable;

        private string _activeServerUrl = "";
        private string _boundWifiHost = "";
        private string _pendingConnectUrl = "";
        private bool _pendingSwitchToPlayer;
        private int _pendingPlayIndex = -1;
        private string _selectedArtist = "";
        private bool _artistExactMatch;
        private bool _isUserSeeking;
        private bool _isResumed;
        private bool _isShuffle;
        private RepeatMode _repeatMode = RepeatMode.Off;
        private bool _isLightTheme;
        private bool _isGlassEnabled = true;

        private int _lastShownPosSec = -1;
        private int _lastShownDurSec = -1;
        private int _lastSeekMax = -1;

        private sealed class DrawerAnimUpdateListener : Java.Lang.Object, ValueAnimator.IAnimatorUpdateListener
        {
            private readonly View _target;

            public DrawerAnimUpdateListener(View target)
            {
                _target = target;
            }

            public void OnAnimationUpdate(ValueAnimator animation)
            {
                _target.Invalidate();
            }
        }

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Window?.SetBackgroundDrawable(null);
            SetContentView(Resource.Layout.activity_main);

            _rootFrame = FindViewById<FrameLayout>(Resource.Id.rootFrame)!;
            _mainContent = FindViewById<FrameLayout>(Resource.Id.mainContent)!;
            _topOverlay = FindViewById<LinearLayout>(Resource.Id.topOverlay)!;
            _headerBar = FindViewById<LinearLayout>(Resource.Id.headerBar)!;
            _playerSearchSection = FindViewById<LinearLayout>(Resource.Id.playerSearchSection)!;
            _playerDock = FindViewById<FrameLayout>(Resource.Id.playerDock)!;
            _playerBar = FindViewById<LinearLayout>(Resource.Id.playerBar)!;
            _settingsInner = FindViewById<LinearLayout>(Resource.Id.settingsInner)!;

            _backdrop = new LiquidBackdropView(this);
            _rootFrame.AddView(_backdrop, 0, new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent,
                ViewGroup.LayoutParams.MatchParent));

            _btnMenu = FindViewById<Button>(Resource.Id.btnMenu)!;
            _txtHeaderTitle = FindViewById<TextView>(Resource.Id.txtHeaderTitle)!;
            _tabPlayer = FindViewById<FrameLayout>(Resource.Id.tabPlayer)!;
            _tabSettings = FindViewById<ScrollView>(Resource.Id.tabSettings)!;

            _drawerOverlay = FindViewById<FrameLayout>(Resource.Id.drawerOverlay)!;
            _drawerScrim = FindViewById<View>(Resource.Id.drawerScrim)!;
            _drawerPanel = FindViewById<LinearLayout>(Resource.Id.drawerPanel)!;
            _txtDrawerTitle = FindViewById<TextView>(Resource.Id.txtDrawerTitle)!;
            _txtDrawerSubtitle = FindViewById<TextView>(Resource.Id.txtDrawerSubtitle)!;
            _btnCloseDrawer = FindViewById<Button>(Resource.Id.btnCloseDrawer)!;
            _edtDrawerArtist = FindViewById<EditText>(Resource.Id.edtDrawerArtist)!;
            _btnDrawerFindArtist = FindViewById<Button>(Resource.Id.btnDrawerFindArtist)!;
            _btnDrawerResetArtist = FindViewById<Button>(Resource.Id.btnDrawerResetArtist)!;
            _listArtists = FindViewById<ListView>(Resource.Id.listArtists)!;
            _btnDrawerPlayer = FindViewById<Button>(Resource.Id.btnDrawerPlayer)!;
            _btnDrawerSettings = FindViewById<Button>(Resource.Id.btnDrawerSettings)!;

            _edtQuery = FindViewById<EditText>(Resource.Id.edtQuery)!;
            _btnSearch = FindViewById<Button>(Resource.Id.btnSearch)!;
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

            _txtSettingsHeading = FindViewById<TextView>(Resource.Id.txtSettingsHeading)!;
            _txtSettingsDesc = FindViewById<TextView>(Resource.Id.txtSettingsDesc)!;
            _txtThemeLabel = FindViewById<TextView>(Resource.Id.txtThemeLabel)!;
            _btnThemeDark = FindViewById<Button>(Resource.Id.btnThemeDark)!;
            _btnThemeLight = FindViewById<Button>(Resource.Id.btnThemeLight)!;
            _txtGlassLabel = FindViewById<TextView>(Resource.Id.txtGlassLabel)!;
            _btnGlassOn = FindViewById<Button>(Resource.Id.btnGlassOn)!;
            _btnGlassOff = FindViewById<Button>(Resource.Id.btnGlassOff)!;
            _txtServerUrlLabel = FindViewById<TextView>(Resource.Id.txtServerUrlLabel)!;
            _edtServerUrl = FindViewById<EditText>(Resource.Id.edtServerUrl)!;
            _chkAutoConnect = FindViewById<CheckBox>(Resource.Id.chkAutoConnect)!;
            _btnSaveConnect = FindViewById<Button>(Resource.Id.btnSaveConnect)!;
            _btnUseAdbLocal = FindViewById<Button>(Resource.Id.btnUseAdbLocal)!;
            _txtSettingsStatus = FindViewById<TextView>(Resource.Id.txtSettingsStatus)!;
            _btnBackToPlayer = FindViewById<Button>(Resource.Id.btnBackToPlayer)!;

            _density = Resources?.DisplayMetrics?.Density ?? 3f;

            _glassController = new LiquidBackdropController(
                _rootFrame,
                _backdrop,
                _tabPlayer,
                _listTracks,
                _tabSettings,
                _mainContent,
                _drawerOverlay);

            InitLiquidGlassSurfaces();

            _topOverlay.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_topOverlay, applyTop: true, applyBottom: false));
            _playerDock.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_playerDock, applyTop: false, applyBottom: true, extraBottomPx: (int)(6 * _density)));
            _settingsInner.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_settingsInner, applyTop: false, applyBottom: true, extraBottomPx: (int)(16 * _density)));
            _drawerPanel.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_drawerPanel, applyTop: true, applyBottom: true, extraBottomPx: (int)(12 * _density)));

            _topOverlay.LayoutChange += (_, _) => SyncScrollPadding();
            _playerDock.LayoutChange += (_, _) => SyncScrollPadding();

            _trackAdapter = new TrackListAdapter(this, _visibleTracks, _density, _glassController);
            _listTracks.Adapter = _trackAdapter;
            _listTracks.Scroll += (_, _) => _glassController.InvalidateGlass();

            _artistAdapter = new ArtistListAdapter(this, _visibleArtists, _density);
            _listArtists.Adapter = _artistAdapter;

            _handler = new Handler(Looper.MainLooper!);

            if (OperatingSystem.IsAndroidVersionAtLeast(33) &&
                CheckSelfPermission(PostNotificationsPermission) != Android.Content.PM.Permission.Granted)
            {
                RequestPermissions(new[] { PostNotificationsPermission }, ReqNotifications);
            }

            BindToPlaybackService();

            _btnMenu.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnMenu);
                if (_isDrawerOpen) CloseDrawer();
                else OpenDrawer();
            };
            _btnCloseDrawer.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnCloseDrawer);
                CloseDrawer();
            };
            _drawerScrim.Click += (_, _) => CloseDrawer();

            _edtDrawerArtist.TextChanged += (_, _) => ScheduleArtistFilter();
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

            _btnDrawerFindArtist.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnDrawerFindArtist);
                SelectArtistFromSearchInput();
            };

            _btnDrawerResetArtist.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnDrawerResetArtist);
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

            _btnThemeDark.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnThemeDark);
                SetAppTheme(false);
            };

            _btnThemeLight.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnThemeLight);
                SetAppTheme(true);
            };

            _btnGlassOn.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnGlassOn);
                SetGlassEnabled(true);
            };

            _btnGlassOff.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnGlassOff);
                SetGlassEnabled(false);
            };

            _btnDrawerPlayer.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnDrawerPlayer);
                ShowPlayerTab();
                CloseDrawer();
            };

            _btnDrawerSettings.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnDrawerSettings);
                ShowSettingsTab();
                CloseDrawer();
            };

            _btnBackToPlayer.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnBackToPlayer);
                ShowPlayerTab();
            };

            _btnUseAdbLocal.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnUseAdbLocal);
                _edtServerUrl.Text = "http://127.0.0.1:8080";
            };

            _btnSaveConnect.Click += async (_, _) =>
            {
                try
                {
                    HideKeyboard();
                    AnimateLiquidTap(_btnSaveConnect);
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
                }
                catch (Exception ex)
                {
                    _btnSaveConnect.Enabled = true;
                    _txtSettingsStatus.Text = $"Ошибка сохранения: {ex.GetType().Name}: {ex.Message}";
                }
            };

            _btnSearch.Click += (_, _) =>
            {
                HideKeyboard();
                AnimateLiquidTap(_btnSearch);
                CancelQueryDebounce();
                ApplyFilter();
            };
            _edtQuery.TextChanged += (_, _) => ScheduleQueryFilter();
            _edtQuery.EditorAction += (_, e) =>
            {
                if (e.ActionId == ImeAction.Search || e.ActionId == ImeAction.Done)
                {
                    HideKeyboard();
                    CancelQueryDebounce();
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
                AnimateLiquidTap(_btnShuffle);
                _isShuffle = !_isShuffle;
                _service?.SetModes(_isShuffle, _repeatMode);
                SavePlaybackPreferences();
                UpdateModeButtons();
            };

            _btnRepeat.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnRepeat);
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
                AnimateLiquidTap(_btnPlayPause);
                EnsureServiceStartedForControl();
                _service?.TogglePlayPause();
            };
            _btnPrev.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnPrev);
                EnsureServiceStartedForControl();
                _service?.PlayPrevious();
            };
            _btnNext.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnNext);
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
            _isLightTheme = prefs?.GetBoolean(KeyIsLightTheme, false) ?? false;
            _isGlassEnabled = prefs?.GetBoolean(KeyGlassEnabled, true) ?? true;

            _chkAutoConnect.Checked = autoConnect;
            ApplyLiquidGlassTheme();

            if (!string.IsNullOrWhiteSpace(savedUrl))
            {
                _activeServerUrl = NormalizeServerUrl(savedUrl);
                _edtServerUrl.Text = _activeServerUrl;
                ShowPlayerTab(animate: false);

                if (autoConnect)
                {
                    _ = StartConnectFlowAsync(_activeServerUrl, switchToPlayerOnSuccess: false);
                }
                else
                {
                    _txtSettingsStatus.Text = $"Сохранённый сервер: {_activeServerUrl}";
                }
            }
            else
            {
                _edtServerUrl.Text = "https://wave.cloudpub.ru/";
                _txtSettingsStatus.Text = "Введите адрес сервера и нажмите «Сохранить и подключиться».";
                ShowSettingsTab(animate: false);
            }
        }

        private void InitLiquidGlassSurfaces()
        {
            _headerGlass = AttachGlass(_headerBar, 24f, 24f, blurDp: 18f, style: LiquidGlassStyle.Clear, elevationDp: 12f);
            _playerGlass = AttachGlass(_playerBar, 30f, 30f, blurDp: 28f, style: LiquidGlassStyle.Player, elevationDp: 0f, clipToOutline: false);
            _queryGlass = AttachGlass(_edtQuery, 16f, 16f, blurDp: 14f, style: LiquidGlassStyle.Clear, elevationDp: 0f);
            _btnSearch.BackgroundTintList = null;
            if (OperatingSystem.IsAndroidVersionAtLeast(21))
            {
                _btnSearch.StateListAnimator = null;
            }
            _searchBtnGlass = AttachGlass(_btnSearch, 14f, 14f, blurDp: 14f, style: LiquidGlassStyle.Clear, elevationDp: 0f);
            _drawerGlass = AttachGlass(_drawerPanel, 0f, 26f, blurDp: 16f, style: LiquidGlassStyle.Dense, elevationDp: 22f, forDrawer: true);
        }

        private LiquidGlassDrawable AttachGlass(
            View view,
            float leftRadiusDp,
            float rightRadiusDp,
            float blurDp,
            LiquidGlassStyle style,
            float elevationDp,
            bool forDrawer = false,
            bool clipToOutline = true)
        {
            var glass = new LiquidGlassDrawable(
                view,
                _glassController,
                _density,
                leftRadiusDp,
                rightRadiusDp,
                blurDp,
                style,
                forDrawer);

            view.Background = glass;
            if (OperatingSystem.IsAndroidVersionAtLeast(21))
            {
                view.Elevation = elevationDp * _density;
                if (clipToOutline)
                {
                    view.OutlineProvider = ViewOutlineProvider.Background;
                    view.ClipToOutline = true;
                }
                else
                {
                    view.OutlineProvider = null;
                    view.ClipToOutline = false;
                }
            }
            return glass;
        }

        private void HideKeyboard()
        {
            try
            {
                var imm = GetSystemService(InputMethodService) as InputMethodManager;
                var token = CurrentFocus?.WindowToken ?? _rootFrame?.WindowToken;
                if (imm != null && token != null)
                {
                    imm.HideSoftInputFromWindow(token, HideSoftInputFlags.None);
                }
                CurrentFocus?.ClearFocus();
            }
            catch { }
        }

        protected override void OnResume()
        {
            base.OnResume();
            _isResumed = true;
            _trackAdapter.SetUiActive(_tabPlayer.Visibility == ViewStates.Visible);
            SyncPlayerUiFromService();
            UpdateProgressLoopState();
            _rootFrame.Post(() => _glassController.InvalidateGlass());
        }

        protected override void OnPause()
        {
            _isResumed = false;
            _trackAdapter.SetUiActive(false);
            StopProgressLoop();
            base.OnPause();
        }

        private void ScheduleQueryFilter()
        {
            CancelQueryDebounce();
            _queryDebounceRunnable = () =>
            {
                _queryDebounceRunnable = null;
                ApplyFilter();
            };
            _handler?.PostDelayed(_queryDebounceRunnable, SearchDebounceMs);
        }

        private void CancelQueryDebounce()
        {
            if (_queryDebounceRunnable != null)
            {
                _handler?.RemoveCallbacks(_queryDebounceRunnable);
                _queryDebounceRunnable = null;
            }
        }

        private void ScheduleArtistFilter()
        {
            CancelArtistDebounce();
            _artistDebounceRunnable = () =>
            {
                _artistDebounceRunnable = null;
                RefreshArtistListFilter();
            };
            _handler?.PostDelayed(_artistDebounceRunnable, SearchDebounceMs);
        }

        private void CancelArtistDebounce()
        {
            if (_artistDebounceRunnable != null)
            {
                _handler?.RemoveCallbacks(_artistDebounceRunnable);
                _artistDebounceRunnable = null;
            }
        }

        private void SetAppTheme(bool isLight)
        {
            _isLightTheme = isLight;
            var editor = GetSharedPreferences(PrefsName, FileCreationMode.Private)?.Edit();
            editor?.PutBoolean(KeyIsLightTheme, isLight);
            editor?.Apply();
            ApplyLiquidGlassTheme();
        }

        private void SetGlassEnabled(bool enabled)
        {
            _isGlassEnabled = enabled;
            var editor = GetSharedPreferences(PrefsName, FileCreationMode.Private)?.Edit();
            editor?.PutBoolean(KeyGlassEnabled, enabled);
            editor?.Apply();
            ApplyLiquidGlassTheme();
        }

        private void UpdateSystemBarsAppearance(bool isLight)
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(30)) return;
            try
            {
                const int appearanceLightStatusBars = 8;
                const int appearanceLightNavigationBars = 16;
                int mask = appearanceLightStatusBars | appearanceLightNavigationBars;
                Window?.InsetsController?.SetSystemBarsAppearance(isLight ? mask : 0, mask);
            }
            catch { }
        }

        private void SyncScrollPadding()
        {
            int topH = _topOverlay.Height;
            int bottomH = _playerDock.Height;
            int sidePad = (int)(12 * _density);
            int padTop = topH > 0 ? topH + (int)(8 * _density) : (int)(140 * _density);
            int padBot = bottomH > 0 ? bottomH + (int)(10 * _density) : (int)(230 * _density);

            if (_listTracks.PaddingTop != padTop || _listTracks.PaddingBottom != padBot)
            {
                _listTracks.SetPadding(sidePad, padTop, sidePad, padBot);
            }

            int settingsTop = _headerBar.Height > 0
                ? _headerBar.Height + _topOverlay.PaddingTop + (int)(16 * _density)
                : (int)(96 * _density);
            int settingsH = (int)(16 * _density);
            if (_settingsInner.PaddingTop != settingsTop)
            {
                _settingsInner.SetPadding(settingsH, settingsTop, settingsH, _settingsInner.PaddingBottom);
            }

            _glassController.InvalidateGlass();
        }

        private void ApplyLiquidGlassTheme()
        {
            UpdateSystemBarsAppearance(_isLightTheme);
            _backdrop.SetLightTheme(_isLightTheme);
            _glassController.SetGlassEnabled(_isGlassEnabled);
            _trackAdapter.SetLightTheme(_isLightTheme);
            _trackAdapter.SetGlassEnabled(_isGlassEnabled);
            _artistAdapter.SetLightTheme(_isLightTheme);
            _artistAdapter.SetGlassEnabled(_isGlassEnabled);

            if (_isGlassEnabled)
            {
                _drawerScrim.SetBackgroundColor(_isLightTheme ? Color.Argb(34, 20, 28, 46) : Color.Argb(44, 4, 5, 10));
            }
            else
            {
                _drawerScrim.SetBackgroundColor(_isLightTheme ? Color.Argb(96, 20, 28, 46) : Color.Argb(150, 4, 5, 10));
            }

            Color primaryText = _isLightTheme ? Color.Rgb(18, 22, 34) : Color.Rgb(255, 255, 255);
            Color secondaryText = _isLightTheme ? Color.Rgb(72, 80, 104) : Color.Rgb(198, 204, 224);
            Color hintText = _isLightTheme ? Color.Rgb(118, 126, 148) : Color.Rgb(164, 172, 196);

            _txtHeaderTitle.SetTextColor(primaryText);
            _txtNowTitle.SetTextColor(primaryText);
            _txtNowArtist.SetTextColor(secondaryText);
            _txtTime.SetTextColor(secondaryText);

            _txtSettingsHeading.SetTextColor(primaryText);
            _txtSettingsDesc.SetTextColor(secondaryText);
            _txtThemeLabel.SetTextColor(primaryText);
            _txtGlassLabel.SetTextColor(primaryText);
            _txtServerUrlLabel.SetTextColor(primaryText);
            _chkAutoConnect.SetTextColor(primaryText);
            _txtSettingsStatus.SetTextColor(primaryText);

            _txtDrawerTitle.SetTextColor(primaryText);
            _txtDrawerSubtitle.SetTextColor(secondaryText);

            _edtQuery.SetTextColor(primaryText);
            _edtQuery.SetHintTextColor(hintText);
            _edtDrawerArtist.SetTextColor(primaryText);
            _edtDrawerArtist.SetHintTextColor(hintText);
            _edtServerUrl.SetTextColor(primaryText);
            _edtServerUrl.SetHintTextColor(hintText);
            _btnSearch.SetTextColor(primaryText);

            if (OperatingSystem.IsAndroidVersionAtLeast(21))
            {
                var seekTint = ColorStateList.ValueOf(primaryText);
                var seekBgTint = ColorStateList.ValueOf(_isLightTheme ? Color.Argb(55, 20, 28, 46) : Color.Argb(65, 255, 255, 255));
                _seekBar.ProgressTintList = seekTint;
                _seekBar.ThumbTintList = seekTint;
                _seekBar.ProgressBackgroundTintList = seekBgTint;
                _chkAutoConnect.ButtonTintList = seekTint;
            }

            _headerGlass.SetLightTheme(_isLightTheme);
            _playerGlass.SetLightTheme(_isLightTheme);
            _queryGlass.SetLightTheme(_isLightTheme);
            _searchBtnGlass.SetLightTheme(_isLightTheme);
            _drawerGlass.SetLightTheme(_isLightTheme);

            ApplyLiquidGlassField(_edtDrawerArtist, 16f);
            ApplyLiquidGlassField(_edtServerUrl, 16f);
            ApplyLiquidGlassField(_txtSettingsStatus, 18f);

            ApplyLiquidButton(_btnMenu, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnCloseDrawer, isPrimary: false, radiusDp: 14f);

            ApplyLiquidButton(_btnPlayPause, isPrimary: true, radiusDp: 20f, softBorder: true);
            ApplyLiquidButton(_btnPrev, isPrimary: false, radiusDp: 16f, softBorder: true);
            ApplyLiquidButton(_btnNext, isPrimary: false, radiusDp: 16f, softBorder: true);

            ApplyLiquidButton(_btnDrawerFindArtist, isPrimary: true, radiusDp: 14f);
            ApplyLiquidButton(_btnDrawerResetArtist, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnDrawerPlayer, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnDrawerSettings, isPrimary: false, radiusDp: 14f);

            ApplyLiquidButton(_btnSaveConnect, isPrimary: true, radiusDp: 16f);
            ApplyLiquidButton(_btnUseAdbLocal, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnBackToPlayer, isPrimary: false, radiusDp: 14f);

            ApplyLiquidButton(_btnThemeDark, isPrimary: !_isLightTheme, radiusDp: 14f);
            ApplyLiquidButton(_btnThemeLight, isPrimary: _isLightTheme, radiusDp: 14f);

            ApplyLiquidButton(_btnGlassOn, isPrimary: _isGlassEnabled, radiusDp: 14f);
            ApplyLiquidButton(_btnGlassOff, isPrimary: !_isGlassEnabled, radiusDp: 14f);

            UpdateModeButtons();
            _glassController.InvalidateGlass();
        }

        private void ApplyLiquidGlassField(View view, float radiusDp)
        {
            float r = radiusDp * _density;
            int strokePx = (int)Math.Max(1, _density);

            int[] colors;
            Color stroke;
            if (_isGlassEnabled)
            {
                colors = _isLightTheme
                    ? new[] { Color.Argb(92, 255, 255, 255).ToArgb(), Color.Argb(56, 235, 241, 255).ToArgb() }
                    : new[] { Color.Argb(58, 255, 255, 255).ToArgb(), Color.Argb(24, 255, 255, 255).ToArgb() };
                stroke = _isLightTheme ? Color.Argb(180, 255, 255, 255) : Color.Argb(86, 255, 255, 255);
            }
            else
            {
                colors = _isLightTheme
                    ? new[] { Color.Rgb(255, 255, 255).ToArgb(), Color.Rgb(244, 248, 253).ToArgb() }
                    : new[] { Color.Rgb(28, 32, 46).ToArgb(), Color.Rgb(22, 26, 38).ToArgb() };
                stroke = _isLightTheme ? Color.Rgb(206, 216, 234) : Color.Rgb(52, 60, 84);
            }

            var body = new GradientDrawable(GradientDrawable.Orientation.TopBottom, colors);
            body.SetCornerRadius(r);
            body.SetStroke(strokePx, stroke);
            view.Background = body;
        }

        private void ApplyLiquidButton(Button btn, bool isPrimary, float radiusDp, bool softBorder = false)
        {
            btn.BackgroundTintList = null;
            if (OperatingSystem.IsAndroidVersionAtLeast(21))
            {
                btn.StateListAnimator = null;
                btn.Elevation = 0f;
            }

            float r = radiusDp * _density;
            int strokePx = softBorder
                ? (int)Math.Max(1, 0.8f * _density)
                : (int)Math.Max(1, (isPrimary ? 1.25f : 1.0f) * _density);

            int[] fillColors;
            Color strokeColor;
            Color textColor;

            if (_isGlassEnabled)
            {
                if (_isLightTheme)
                {
                    if (isPrimary)
                    {
                        fillColors = new[] { Color.Argb(112, 24, 34, 58).ToArgb(), Color.Argb(76, 16, 22, 40).ToArgb() };
                        strokeColor = Color.Argb(softBorder ? 110 : 165, 255, 255, 255);
                        textColor = Color.Rgb(255, 255, 255);
                    }
                    else
                    {
                        fillColors = new[] { Color.Argb(68, 255, 255, 255).ToArgb(), Color.Argb(32, 232, 240, 255).ToArgb() };
                        strokeColor = Color.Argb(softBorder ? 105 : 165, 255, 255, 255);
                        textColor = Color.Rgb(18, 22, 34);
                    }
                }
                else
                {
                    if (isPrimary)
                    {
                        fillColors = new[] { Color.Argb(96, 255, 255, 255).ToArgb(), Color.Argb(46, 205, 224, 255).ToArgb() };
                        strokeColor = Color.Argb(softBorder ? 115 : 185, 255, 255, 255);
                        textColor = Color.Rgb(255, 255, 255);
                    }
                    else
                    {
                        fillColors = new[] { Color.Argb(36, 255, 255, 255).ToArgb(), Color.Argb(14, 255, 255, 255).ToArgb() };
                        strokeColor = Color.Argb(softBorder ? 48 : 90, 255, 255, 255);
                        textColor = Color.Rgb(245, 247, 255);
                    }
                }
            }
            else
            {
                if (_isLightTheme)
                {
                    if (isPrimary)
                    {
                        fillColors = new[] { Color.Rgb(34, 44, 72).ToArgb(), Color.Rgb(22, 28, 48).ToArgb() };
                        strokeColor = Color.Rgb(58, 72, 112);
                        textColor = Color.Rgb(255, 255, 255);
                    }
                    else
                    {
                        fillColors = new[] { Color.Rgb(240, 244, 252).ToArgb(), Color.Rgb(226, 233, 246).ToArgb() };
                        strokeColor = Color.Rgb(198, 209, 228);
                        textColor = Color.Rgb(20, 24, 38);
                    }
                }
                else
                {
                    if (isPrimary)
                    {
                        fillColors = new[] { Color.Rgb(62, 76, 116).ToArgb(), Color.Rgb(46, 56, 88).ToArgb() };
                        strokeColor = Color.Rgb(104, 124, 178);
                        textColor = Color.Rgb(255, 255, 255);
                    }
                    else
                    {
                        fillColors = new[] { Color.Rgb(34, 39, 56).ToArgb(), Color.Rgb(26, 30, 44).ToArgb() };
                        strokeColor = Color.Rgb(58, 66, 92);
                        textColor = Color.Rgb(240, 244, 255);
                    }
                }
            }

            var body = new GradientDrawable(GradientDrawable.Orientation.TopBottom, fillColors);
            body.SetCornerRadius(r);
            body.SetStroke(strokePx, strokeColor);

            btn.Background = body;
            btn.SetTextColor(textColor);
        }

        private static void AnimateLiquidTap(View view)
        {
            view.Animate()?.Cancel();
            view.ScaleX = 0.92f;
            view.ScaleY = 0.92f;
            view.Animate()?
                .ScaleX(1f)
                .ScaleY(1f)
                .SetDuration(180)
                .SetInterpolator(new DecelerateInterpolator(1.6f))
                .Start();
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
                    UpdateProgressLoopState();
                }
            });

            var intent = new Intent(this, typeof(WavePlaybackService));
            _isBound = BindService(intent, _serviceConn, Bind.AutoCreate);
        }

        private void EnsureServiceStartedForControl()
        {
            var intent = new Intent(this, typeof(WavePlaybackService));
            if (OperatingSystem.IsAndroidVersionAtLeast(26))
            {
                StartForegroundService(intent);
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
            RunOnUiThread(() =>
            {
                SyncPlayerUiFromService();
                UpdateProgressLoopState();
            });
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

            _trackAdapter.SetPlaybackState(_service.CurrentTrackId, _service.IsPlaying);

            if (_service.IsBuffering)
            {
                _btnPlayPause.Text = "Загрузка...";
            }
            else
            {
                _btnPlayPause.Text = _service.IsPlaying ? "Пауза" : "Играть";
            }

            UpdateProgressUi(_service.PositionMs, _service.DurationMs);
        }

        private void UpdateProgressUi(int posMs, int durMs)
        {
            int safeMax = Math.Max(durMs, 1);
            if (_lastSeekMax != safeMax)
            {
                _lastSeekMax = safeMax;
                _seekBar.Max = safeMax;
            }

            if (!_isUserSeeking)
            {
                _seekBar.Progress = posMs;
            }

            int posSec = Math.Max(0, posMs / 1000);
            int durSec = Math.Max(0, durMs / 1000);
            if (_lastShownPosSec != posSec || _lastShownDurSec != durSec)
            {
                _lastShownPosSec = posSec;
                _lastShownDurSec = durSec;
                _txtTime.Text = $"{posSec / 60}:{posSec % 60:D2} / {durSec / 60}:{durSec % 60:D2}";
            }
        }

        private async Task StartConnectFlowAsync(string baseUrl, bool switchToPlayerOnSuccess)
        {
            try
            {
                int targetSdk = (int)(ApplicationInfo?.TargetSdkVersion ?? 0);
                if (OperatingSystem.IsAndroidVersionAtLeast(37) &&
                    targetSdk >= 37 &&
                    IsPrivateLanUrl(baseUrl) &&
                    CheckSelfPermission(LocalNetworkPermission) != Android.Content.PM.Permission.Granted)
                {
                    _pendingConnectUrl = baseUrl;
                    _pendingSwitchToPlayer = switchToPlayerOnSuccess;
                    _txtSettingsStatus.Text = "Запрос разрешения на доступ к локальной сети...";
                    RequestPermissions(new[] { LocalNetworkPermission }, ReqLocalNetwork);
                    return;
                }

                await LoadServerTracksAsync(baseUrl, switchToPlayerOnSuccess);
            }
            catch (Exception ex)
            {
                _btnSaveConnect.Enabled = true;
                _txtSettingsStatus.Text = $"Ошибка запуска подключения: {ex.GetType().Name}: {ex.Message}";
            }
        }

        public override async void OnRequestPermissionsResult(int requestCode, string[] permissions, Android.Content.PM.Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == ReqLocalNetwork && !string.IsNullOrEmpty(_pendingConnectUrl))
            {
                string url = _pendingConnectUrl;
                bool sw = _pendingSwitchToPlayer;
                _pendingConnectUrl = "";
                try
                {
                    await LoadServerTracksAsync(url, sw);
                }
                catch (Exception ex)
                {
                    _btnSaveConnect.Enabled = true;
                    _txtSettingsStatus.Text = $"Ошибка подключения: {ex.GetType().Name}: {ex.Message}";
                }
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
            if (!OperatingSystem.IsAndroidVersionAtLeast(23)) return;
            if (!IsPrivateLanUrl(baseUrl) || !System.Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
            {
                UnbindWifi();
                return;
            }
            if (string.Equals(_boundWifiHost, uri.Host, StringComparison.OrdinalIgnoreCase)) return;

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
                        _boundWifiHost = uri.Host;
                        break;
                    }
                }
            }
            catch { }
        }

        private void UnbindWifi()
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

        private void OpenDrawer()
        {
            if (_isDrawerOpen) return;
            _isDrawerOpen = true;
            HideKeyboard();
            _drawerOverlay.Visibility = ViewStates.Visible;
            _drawerPanel.RequestApplyInsets();

            float widthPx = _drawerPanel.Width > 0 ? _drawerPanel.Width : 294f * _density;
            _drawerPanel.Animate()?.Cancel();
            _drawerScrim.Animate()?.Cancel();
            _mainContent.Animate()?.Cancel();

            _drawerPanel.TranslationX = -widthPx;
            _drawerScrim.Alpha = 0f;

            _drawerScrim.Animate()?
                .Alpha(1f)
                .SetDuration(220)
                .SetInterpolator(new DecelerateInterpolator(1.5f))
                .Start();

            var panelAnim = _drawerPanel.Animate();
            if (panelAnim != null)
            {
                panelAnim.TranslationX(0f)
                    .SetDuration(240)
                    .SetInterpolator(new DecelerateInterpolator(1.8f));
                if (OperatingSystem.IsAndroidVersionAtLeast(19))
                {
                    _drawerAnimListener ??= new DrawerAnimUpdateListener(_drawerPanel);
                    panelAnim.SetUpdateListener(_drawerAnimListener);
                }
                panelAnim.WithEndAction(new Java.Lang.Runnable(() =>
                {
                    _drawerPanel.Invalidate();
                    _glassController.InvalidateGlass();
                }));
                panelAnim.Start();
            }

            _mainContent.Animate()?
                .ScaleX(0.96f)
                .ScaleY(0.96f)
                .SetDuration(240)
                .SetInterpolator(new DecelerateInterpolator(1.6f))
                .Start();
        }

        private void CloseDrawer()
        {
            if (!_isDrawerOpen) return;
            _isDrawerOpen = false;
            HideKeyboard();
            float widthPx = _drawerPanel.Width > 0 ? _drawerPanel.Width : 294f * _density;

            _drawerPanel.Animate()?.Cancel();
            _drawerScrim.Animate()?.Cancel();
            _mainContent.Animate()?.Cancel();

            _drawerScrim.Animate()?
                .Alpha(0f)
                .SetDuration(190)
                .SetInterpolator(new DecelerateInterpolator(1.4f))
                .Start();

            var panelAnim = _drawerPanel.Animate();
            if (panelAnim != null)
            {
                panelAnim.TranslationX(-widthPx)
                    .SetDuration(210)
                    .SetInterpolator(new DecelerateInterpolator(1.6f));
                if (OperatingSystem.IsAndroidVersionAtLeast(19))
                {
                    _drawerAnimListener ??= new DrawerAnimUpdateListener(_drawerPanel);
                    panelAnim.SetUpdateListener(_drawerAnimListener);
                }
                panelAnim.Start();
            }

            _mainContent.Animate()?
                .ScaleX(1f)
                .ScaleY(1f)
                .SetDuration(210)
                .SetInterpolator(new DecelerateInterpolator(1.5f))
                .Start();

            _handler?.PostDelayed(() =>
            {
                if (!_isDrawerOpen)
                {
                    _drawerOverlay.Visibility = ViewStates.Gone;
                }
            }, 220);
        }

        private void SelectArtistFromSearchInput()
        {
            CancelArtistDebounce();
            string query = (_edtDrawerArtist.Text ?? "").Trim();
            _selectedArtist = query;
            _artistExactMatch = false;
            _artistAdapter.SetSelectedArtist(_selectedArtist);
            ApplyFilter();
            ShowPlayerTab();
            CloseDrawer();
        }

        private void ShowPlayerTab(bool animate = true)
        {
            HideKeyboard();
            bool wasHidden = _tabPlayer.Visibility != ViewStates.Visible;
            _tabPlayer.Visibility = ViewStates.Visible;
            _playerSearchSection.Visibility = ViewStates.Visible;
            _tabSettings.Visibility = ViewStates.Gone;
            _txtHeaderTitle.Text = string.IsNullOrEmpty(_selectedArtist) ? "Wave" : _selectedArtist;
            SyncScrollPadding();
            _trackAdapter.SetUiActive(_isResumed);
            UpdateProgressLoopState();
            _rootFrame.Post(() => _glassController.InvalidateGlass());

            if (animate && wasHidden)
            {
                AnimateTabIn(_tabPlayer);
            }
        }

        private void ShowSettingsTab(bool animate = true)
        {
            HideKeyboard();
            bool wasHidden = _tabSettings.Visibility != ViewStates.Visible;
            _tabPlayer.Visibility = ViewStates.Gone;
            _playerSearchSection.Visibility = ViewStates.Gone;
            _tabSettings.Visibility = ViewStates.Visible;
            _txtHeaderTitle.Text = "Настройки";
            _settingsInner.RequestApplyInsets();
            SyncScrollPadding();
            _trackAdapter.SetUiActive(false);
            StopProgressLoop();
            _rootFrame.Post(() => _glassController.InvalidateGlass());

            if (animate && wasHidden)
            {
                AnimateTabIn(_tabSettings);
            }
        }

        private void AnimateTabIn(View view)
        {
            view.Animate()?.Cancel();
            view.Alpha = 0f;
            view.TranslationY = 14f * _density;
            view.Animate()?
                .Alpha(1f)
                .TranslationY(0f)
                .SetDuration(200)
                .SetInterpolator(new DecelerateInterpolator(1.6f))
                .WithEndAction(new Java.Lang.Runnable(() => _glassController.InvalidateGlass()))
                .Start();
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
            ApplyLiquidButton(_btnShuffle, isPrimary: _isShuffle, radiusDp: 13f, softBorder: true);

            bool repeatActive = _repeatMode != RepeatMode.Off;
            _btnRepeat.Text = _repeatMode switch
            {
                RepeatMode.All => "Повтор: Все",
                RepeatMode.One => "Повтор: 1 трек",
                _ => "Повтор: Выкл"
            };
            ApplyLiquidButton(_btnRepeat, isPrimary: repeatActive, radiusDp: 13f, softBorder: true);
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
            _txtSettingsStatus.Text = $"Загрузка списка треков с {baseUrl}...";

            TryBindWifiForLan(baseUrl);

            try
            {
                var (loaded, artists) = await Task.Run(async () =>
                {
                    using var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(15));
                    using var response = await Http.GetAsync(
                        $"{baseUrl}/api/downloaded",
                        HttpCompletionOption.ResponseHeadersRead,
                        cts.Token);

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new HttpRequestException($"Сервер вернул HTTP {(int)response.StatusCode}");
                    }

                    await using var stream = await response.Content.ReadAsStreamAsync(cts.Token);
                    using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cts.Token);

                    var tracks = ParseServerTracks(doc.RootElement, baseUrl);
                    var builtArtists = BuildArtistIndex(tracks);
                    return (tracks, builtArtists);
                });

                _allTracks.Clear();
                _allTracks.AddRange(loaded);

                _allArtists.Clear();
                _allArtists.AddRange(artists);

                RefreshArtistListFilter();
                ApplyFilter();

                string okText = _allTracks.Count > 0
                    ? $"Сервер подключён: доступно {_allTracks.Count} треков"
                    : "Сервер подключён, но список треков на сервере пуст";

                _txtSettingsStatus.Text = $"Успешно: {baseUrl}\n{okText}";

                if (switchToPlayerOnSuccess)
                {
                    ShowPlayerTab();
                }
            }
            catch (TaskCanceledException)
            {
                string err = $"Тайм-аут подключения к {baseUrl}. Проверьте сеть и адрес сервера.";
                _txtSettingsStatus.Text = err;
            }
            catch (Exception ex)
            {
                string detail = ex.InnerException?.Message ?? ex.Message;
                string err = $"Ошибка подключения: {detail}";
                _txtSettingsStatus.Text = err;
            }
            finally
            {
                _btnSaveConnect.Enabled = true;
            }
        }

        private static List<ArtistEntry> BuildArtistIndex(List<StreamTrack> tracks)
        {
            var result = new List<ArtistEntry>
            {
                new ArtistEntry { Name = "", Count = tracks.Count, IsAllItem = true }
            };

            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var displayNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var t in tracks)
            {
                string artist = string.IsNullOrWhiteSpace(t.Artist) ? "Неизвестный исполнитель" : t.Artist.Trim();
                if (!counts.ContainsKey(artist))
                {
                    counts[artist] = 0;
                    displayNames[artist] = artist;
                }
                counts[artist]++;
            }

            var sorted = new List<ArtistEntry>(counts.Count);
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
            result.AddRange(sorted);
            return result;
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

            _trackAdapter.SetPlaybackState(_service?.CurrentTrackId ?? "", _service?.IsPlaying ?? false, notify: false);
            _trackAdapter.NotifyDataSetChanged();
            _service?.SetPlaylist(_visibleTracks, _activeServerUrl);
            _rootFrame.Post(() => _glassController.InvalidateGlass());

            if (_tabPlayer.Visibility == ViewStates.Visible)
            {
                _txtHeaderTitle.Text = string.IsNullOrEmpty(_selectedArtist) ? "Wave" : _selectedArtist;
            }
        }

        private static List<StreamTrack> ParseServerTracks(JsonElement root, string baseUrl)
        {
            JsonElement listElem = root;
            if (listElem.ValueKind == JsonValueKind.Object)
            {
                if (listElem.TryGetProperty("tracks", out var t)) listElem = t;
                else if (listElem.TryGetProperty("data", out var d)) listElem = d;
            }

            if (listElem.ValueKind != JsonValueKind.Array) return new List<StreamTrack>();

            var result = new List<StreamTrack>(listElem.GetArrayLength());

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

        private void UpdateProgressLoopState()
        {
            bool shouldRun = _isResumed &&
                             _tabPlayer.Visibility == ViewStates.Visible &&
                             _service != null &&
                             _service.IsPrepared &&
                             _service.IsPlaying;

            if (shouldRun)
            {
                if (_progressRunnable == null) StartProgressLoop();
            }
            else
            {
                StopProgressLoop();
            }
        }

        private void StartProgressLoop()
        {
            StopProgressLoop();
            Action loop = null!;
            loop = () =>
            {
                if (!_isResumed || _tabPlayer.Visibility != ViewStates.Visible ||
                    _service == null || !_service.IsPrepared || !_service.IsPlaying)
                {
                    _progressRunnable = null;
                    return;
                }

                int pos = _service.PositionMs;
                int dur = _service.DurationMs;
                UpdateProgressUi(pos, dur);

                int delayMs = 1000 - (pos % 1000);
                if (delayMs < 200) delayMs += 1000;
                _handler?.PostDelayed(loop, delayMs);
            };
            _progressRunnable = loop;
            _handler?.Post(loop);
        }

        private void StopProgressLoop()
        {
            if (_progressRunnable != null)
            {
                _handler?.RemoveCallbacks(_progressRunnable);
                _progressRunnable = null;
            }
        }

        protected override void OnDestroy()
        {
            StopProgressLoop();
            CancelQueryDebounce();
            CancelArtistDebounce();
            UnbindWifi();

            _drawerAnimListener?.Dispose();
            _drawerAnimListener = null;

            _glassController?.Dispose();
            _headerGlass?.Dispose();
            _playerGlass?.Dispose();
            _queryGlass?.Dispose();
            _searchBtnGlass?.Dispose();
            _drawerGlass?.Dispose();

            if (_service != null)
            {
                _service.StateChanged -= OnServiceStateChanged;
            }
            if (_isBound && _serviceConn != null)
            {
                UnbindService(_serviceConn);
                _isBound = false;
            }
            _serviceConn?.Dispose();
            base.OnDestroy();
        }
    }
}