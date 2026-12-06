using Android.Animation;
using Android.App;
using Android.Content;
using Android.Content.Res;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Text;
using Android.Views;
using Android.Views.Animations;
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

    // Живой мягкий стеклянный фон без жёлтых оттенков (для тёмной и светлой темы)
    internal sealed class LiquidBackdropView : View
    {
        private readonly Paint _orbPaint = new Paint(PaintFlags.AntiAlias);
        private RadialGradient? _orb1;
        private RadialGradient? _orb2;
        private RadialGradient? _orb3;
        private ValueAnimator? _animator;
        private float _phase;
        private float _w;
        private float _h;
        private bool _isLight;

        public LiquidBackdropView(Context context) : base(context)
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(31))
            {
                SetRenderEffect(RenderEffect.CreateBlurEffect(75f, 75f, Shader.TileMode.Clamp!));
            }
        }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
            RebuildOrbs();
            Invalidate();
        }

        protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
        {
            base.OnSizeChanged(w, h, oldw, oldh);
            _w = w;
            _h = h;
            RebuildOrbs();
        }

        private void RebuildOrbs()
        {
            if (_w <= 0 || _h <= 0) return;

            float r1 = Math.Max(_w, _h) * 0.46f;
            float r2 = Math.Max(_w, _h) * 0.52f;
            float r3 = Math.Max(_w, _h) * 0.44f;

            if (_isLight)
            {
                _orb1 = new RadialGradient(0f, 0f, r1,
                    new int[] { Color.Argb(145, 120, 172, 255), Color.Argb(50, 160, 198, 255), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f },
                    Shader.TileMode.Clamp!);

                _orb2 = new RadialGradient(0f, 0f, r2,
                    new int[] { Color.Argb(130, 175, 155, 255), Color.Argb(45, 200, 185, 255), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f },
                    Shader.TileMode.Clamp!);

                _orb3 = new RadialGradient(0f, 0f, r3,
                    new int[] { Color.Argb(125, 118, 214, 232), Color.Argb(40, 165, 230, 240), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f },
                    Shader.TileMode.Clamp!);
            }
            else
            {
                _orb1 = new RadialGradient(0f, 0f, r1,
                    new int[] { Color.Argb(125, 92, 138, 255), Color.Argb(36, 70, 108, 220), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f },
                    Shader.TileMode.Clamp!);

                _orb2 = new RadialGradient(0f, 0f, r2,
                    new int[] { Color.Argb(110, 138, 120, 235), Color.Argb(30, 100, 88, 190), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f },
                    Shader.TileMode.Clamp!);

                _orb3 = new RadialGradient(0f, 0f, r3,
                    new int[] { Color.Argb(96, 68, 190, 220), Color.Argb(26, 56, 155, 195), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f },
                    Shader.TileMode.Clamp!);
            }
        }

        public void StartAmbient()
        {
            if (_animator != null)
            {
                if (!_animator.IsStarted) _animator.Start();
                return;
            }

            _animator = ValueAnimator.OfFloat(0f, (float)(Math.PI * 2.0));
            _animator.SetDuration(14000);
            _animator.RepeatCount = ValueAnimator.Infinite;
            _animator.RepeatMode = ValueAnimatorRepeatMode.Restart;
            _animator.SetInterpolator(new LinearInterpolator());
            _animator.Update += (_, e) =>
            {
                if (e.Animation?.AnimatedValue is Java.Lang.Number num)
                {
                    _phase = num.FloatValue();
                    Invalidate();
                }
            };
            _animator.Start();
        }

        public void StopAmbient()
        {
            _animator?.Cancel();
        }

        protected override void OnDraw(Canvas canvas)
        {
            canvas.DrawColor(_isLight ? Color.Rgb(234, 240, 250) : Color.Rgb(9, 11, 18));
            if (_w <= 0 || _h <= 0) return;

            float sin1 = (float)Math.Sin(_phase);
            float cos1 = (float)Math.Cos(_phase);

            if (_orb1 != null)
            {
                canvas.Save();
                canvas.Translate(_w * (0.24f + 0.16f * cos1), _h * (0.16f + 0.08f * sin1));
                _orbPaint.SetShader(_orb1);
                canvas.DrawCircle(0f, 0f, Math.Max(_w, _h) * 0.46f, _orbPaint);
                canvas.Restore();
            }

            if (_orb2 != null)
            {
                canvas.Save();
                canvas.Translate(_w * (0.78f - 0.14f * sin1), _h * (0.48f + 0.12f * cos1));
                _orbPaint.SetShader(_orb2);
                canvas.DrawCircle(0f, 0f, Math.Max(_w, _h) * 0.52f, _orbPaint);
                canvas.Restore();
            }

            if (_orb3 != null)
            {
                canvas.Save();
                canvas.Translate(_w * (0.34f + 0.18f * sin1), _h * (0.84f - 0.08f * cos1));
                _orbPaint.SetShader(_orb3);
                canvas.DrawCircle(0f, 0f, Math.Max(_w, _h) * 0.44f, _orbPaint);
                canvas.Restore();
            }
        }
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
        private bool _isLight;

        public TrackListAdapter(Context context, IList<StreamTrack> items, float density)
        {
            _context = context;
            _items = items;
            _density = density;
        }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
            NotifyDataSetChanged();
        }

        public void SetActiveTrackId(string trackId)
        {
            if (_activeTrackId == trackId) return;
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
                int padH = (int)(16 * _density);
                int padV = (int)(12 * _density);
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

            txtTitle.Text = isActive ? $"▶  {item.Title}" : item.Title;
            string sub = string.IsNullOrWhiteSpace(item.Folder)
                ? item.Artist
                : $"{item.Artist}  •  {item.Folder}";
            txtSub.Text = sub;

            if (_isLight)
            {
                txtTitle.SetTextColor(isActive ? Color.Rgb(12, 16, 28) : Color.Rgb(24, 28, 42));
                txtSub.SetTextColor(isActive ? Color.Rgb(58, 66, 90) : Color.Rgb(86, 94, 118));

                var body = new GradientDrawable(
                    GradientDrawable.Orientation.TopBottom,
                    isActive
                        ? new int[] { Color.Argb(205, 255, 255, 255).ToArgb(), Color.Argb(175, 224, 235, 255).ToArgb() }
                        : new int[] { Color.Argb(140, 255, 255, 255).ToArgb(), Color.Argb(105, 240, 246, 255).ToArgb() });
                body.SetCornerRadius(16f * _density);
                body.SetStroke(
                    (int)Math.Max(1, _density),
                    isActive ? Color.Argb(145, 70, 96, 160) : Color.Argb(170, 255, 255, 255));
                row.Background = body;
            }
            else
            {
                txtTitle.SetTextColor(Color.Rgb(255, 255, 255));
                txtSub.SetTextColor(isActive ? Color.Rgb(220, 226, 245) : Color.Rgb(186, 192, 214));

                var body = new GradientDrawable(
                    GradientDrawable.Orientation.TopBottom,
                    isActive
                        ? new int[] { Color.Argb(86, 255, 255, 255).ToArgb(), Color.Argb(46, 200, 218, 255).ToArgb() }
                        : new int[] { Color.Argb(40, 255, 255, 255).ToArgb(), Color.Argb(16, 255, 255, 255).ToArgb() });
                body.SetCornerRadius(16f * _density);
                body.SetStroke(
                    (int)Math.Max(1, _density),
                    isActive ? Color.Argb(145, 255, 255, 255) : Color.Argb(52, 255, 255, 255));
                row.Background = body;
            }

            return row;
        }
    }

    internal sealed class ArtistListAdapter : BaseAdapter<ArtistEntry>
    {
        private readonly Context _context;
        private readonly IList<ArtistEntry> _items;
        private readonly float _density;
        private string _selectedArtist = "";
        private bool _isLight;

        public ArtistListAdapter(Context context, IList<ArtistEntry> items, float density)
        {
            _context = context;
            _items = items;
            _density = density;
        }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
            NotifyDataSetChanged();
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
                int padH = (int)(13 * _density);
                int padV = (int)(10 * _density);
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
            txtCount.Text = item.Count.ToString();

            if (_isLight)
            {
                txtName.SetTextColor(isSelected ? Color.Rgb(12, 16, 28) : Color.Rgb(34, 40, 56));
                txtCount.SetTextColor(Color.Rgb(88, 96, 120));

                var card = new GradientDrawable(
                    GradientDrawable.Orientation.TopBottom,
                    isSelected
                        ? new int[] { Color.Argb(215, 255, 255, 255).ToArgb(), Color.Argb(185, 224, 235, 255).ToArgb() }
                        : new int[] { Color.Argb(135, 255, 255, 255).ToArgb(), Color.Argb(95, 244, 248, 255).ToArgb() });
                card.SetCornerRadius(14f * _density);
                card.SetStroke(
                    (int)Math.Max(1, _density),
                    isSelected ? Color.Argb(140, 70, 96, 160) : Color.Argb(150, 255, 255, 255));
                row.Background = card;
            }
            else
            {
                txtName.SetTextColor(isSelected ? Color.Rgb(255, 255, 255) : Color.Rgb(230, 234, 246));
                txtCount.SetTextColor(Color.Rgb(176, 182, 206));

                var card = new GradientDrawable(
                    GradientDrawable.Orientation.TopBottom,
                    isSelected
                        ? new int[] { Color.Argb(78, 255, 255, 255).ToArgb(), Color.Argb(42, 210, 224, 255).ToArgb() }
                        : new int[] { Color.Argb(30, 255, 255, 255).ToArgb(), Color.Argb(12, 255, 255, 255).ToArgb() });
                card.SetCornerRadius(14f * _density);
                card.SetStroke(
                    (int)Math.Max(1, _density),
                    isSelected ? Color.Argb(130, 255, 255, 255) : Color.Argb(38, 255, 255, 255));
                row.Background = card;
            }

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
        private const string KeyIsLightTheme = "is_light_theme";

        private const string LocalNetworkPermission = "android.permission.ACCESS_LOCAL_NETWORK";
        private const string PostNotificationsPermission = "android.permission.POST_NOTIFICATIONS";
        private const int ReqLocalNetwork = 1001;
        private const int ReqNotifications = 1002;

        private static readonly HttpClient Http = new HttpClient(new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(5),
            PooledConnectionLifetime = TimeSpan.FromMinutes(10),
            AutomaticDecompression = System.Net.DecompressionMethods.All,
            UseProxy = false
        })
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        private FrameLayout _rootFrame = null!;
        private LiquidBackdropView _backdrop = null!;
        private FrameLayout _mainContent = null!;
        private LinearLayout _topOverlay = null!;
        private LinearLayout _headerBar = null!;
        private LinearLayout _playerSearchSection = null!;
        private FrameLayout _playerDock = null!;
        private LinearLayout _playerBar = null!;
        private LinearLayout _settingsInner = null!;

        private Button _btnMenu = null!;
        private TextView _txtHeaderTitle = null!;
        private Button _btnRefresh = null!;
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
        private Button _btnDrawerTheme = null!;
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

        private TextView _txtSettingsHeading = null!;
        private TextView _txtSettingsDesc = null!;
        private TextView _txtThemeLabel = null!;
        private Button _btnThemeDark = null!;
        private Button _btnThemeLight = null!;
        private TextView _txtServerUrlLabel = null!;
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
        private string _boundWifiHost = "";
        private string _pendingConnectUrl = "";
        private bool _pendingSwitchToPlayer;
        private int _pendingPlayIndex = -1;
        private string _selectedArtist = "";
        private bool _artistExactMatch;
        private bool _isUserSeeking;
        private bool _isShuffle;
        private RepeatMode _repeatMode = RepeatMode.Off;
        private bool _isLightTheme;

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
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
            _btnRefresh = FindViewById<Button>(Resource.Id.btnRefresh)!;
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
            _btnDrawerTheme = FindViewById<Button>(Resource.Id.btnDrawerTheme)!;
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

            _txtSettingsHeading = FindViewById<TextView>(Resource.Id.txtSettingsHeading)!;
            _txtSettingsDesc = FindViewById<TextView>(Resource.Id.txtSettingsDesc)!;
            _txtThemeLabel = FindViewById<TextView>(Resource.Id.txtThemeLabel)!;
            _btnThemeDark = FindViewById<Button>(Resource.Id.btnThemeDark)!;
            _btnThemeLight = FindViewById<Button>(Resource.Id.btnThemeLight)!;
            _txtServerUrlLabel = FindViewById<TextView>(Resource.Id.txtServerUrlLabel)!;
            _edtServerUrl = FindViewById<EditText>(Resource.Id.edtServerUrl)!;
            _chkAutoConnect = FindViewById<CheckBox>(Resource.Id.chkAutoConnect)!;
            _btnSaveConnect = FindViewById<Button>(Resource.Id.btnSaveConnect)!;
            _btnUseAdbLocal = FindViewById<Button>(Resource.Id.btnUseAdbLocal)!;
            _txtSettingsStatus = FindViewById<TextView>(Resource.Id.txtSettingsStatus)!;
            _btnBackToPlayer = FindViewById<Button>(Resource.Id.btnBackToPlayer)!;

            _density = Resources?.DisplayMetrics?.Density ?? 3f;

            _topOverlay.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_topOverlay, applyTop: true, applyBottom: false));
            _playerDock.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_playerDock, applyTop: false, applyBottom: true, extraBottomPx: (int)(6 * _density)));
            _settingsInner.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_settingsInner, applyTop: false, applyBottom: true, extraBottomPx: (int)(16 * _density)));
            _drawerPanel.SetOnApplyWindowInsetsListener(new SystemBarInsetsListener(_drawerPanel, applyTop: true, applyBottom: true, extraBottomPx: (int)(12 * _density)));

            _topOverlay.LayoutChange += (_, _) => SyncScrollPadding();
            _playerDock.LayoutChange += (_, _) => SyncScrollPadding();

            _trackAdapter = new TrackListAdapter(this, _visibleTracks, _density);
            _listTracks.Adapter = _trackAdapter;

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

            _btnDrawerTheme.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnDrawerTheme);
                SetAppTheme(!_isLightTheme);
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

            _btnRefresh.Click += async (_, _) =>
            {
                AnimateLiquidTap(_btnRefresh);
                if (string.IsNullOrWhiteSpace(_activeServerUrl))
                {
                    ShowSettingsTab();
                    return;
                }
                await StartConnectFlowAsync(_activeServerUrl, switchToPlayerOnSuccess: false);
            };

            _btnUseAdbLocal.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnUseAdbLocal);
                _edtServerUrl.Text = "http://127.0.0.1:8080";
            };

            _btnSaveConnect.Click += async (_, _) =>
            {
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
            };

            _btnSearch.Click += (_, _) =>
            {
                AnimateLiquidTap(_btnSearch);
                ApplyFilter();
            };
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
                    _txtStatus.Text = $"Сохранён сервер: {_activeServerUrl}. Нажмите «Обновить».";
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

        protected override void OnResume()
        {
            base.OnResume();
            _backdrop.StartAmbient();
        }

        protected override void OnPause()
        {
            _backdrop.StopAmbient();
            base.OnPause();
        }

        private void SetAppTheme(bool isLight)
        {
            _isLightTheme = isLight;
            var editor = GetSharedPreferences(PrefsName, FileCreationMode.Private)?.Edit();
            editor?.PutBoolean(KeyIsLightTheme, isLight);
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
        }

        private void ApplyLiquidGlassTheme()
        {
            UpdateSystemBarsAppearance(_isLightTheme);
            _backdrop.SetLightTheme(_isLightTheme);
            _trackAdapter.SetLightTheme(_isLightTheme);
            _artistAdapter.SetLightTheme(_isLightTheme);

            _rootFrame.SetBackgroundColor(_isLightTheme ? Color.Rgb(234, 240, 250) : Color.Rgb(9, 11, 18));
            _drawerScrim.SetBackgroundColor(_isLightTheme ? Color.Argb(64, 20, 28, 46) : Color.Argb(96, 4, 5, 10));

            Color primaryText = _isLightTheme ? Color.Rgb(18, 22, 34) : Color.Rgb(255, 255, 255);
            Color secondaryText = _isLightTheme ? Color.Rgb(72, 80, 104) : Color.Rgb(198, 204, 224);
            Color hintText = _isLightTheme ? Color.Rgb(118, 126, 148) : Color.Rgb(154, 162, 186);

            _txtHeaderTitle.SetTextColor(primaryText);
            _txtStatus.SetTextColor(secondaryText);
            _txtNowTitle.SetTextColor(primaryText);
            _txtNowArtist.SetTextColor(secondaryText);
            _txtTime.SetTextColor(secondaryText);

            _txtSettingsHeading.SetTextColor(primaryText);
            _txtSettingsDesc.SetTextColor(secondaryText);
            _txtThemeLabel.SetTextColor(primaryText);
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

            if (OperatingSystem.IsAndroidVersionAtLeast(21))
            {
                var seekTint = ColorStateList.ValueOf(primaryText);
                var seekBgTint = ColorStateList.ValueOf(_isLightTheme ? Color.Argb(55, 20, 28, 46) : Color.Argb(65, 255, 255, 255));
                _seekBar.ProgressTintList = seekTint;
                _seekBar.ThumbTintList = seekTint;
                _seekBar.ProgressBackgroundTintList = seekBgTint;
                _chkAutoConnect.ButtonTintList = seekTint;
            }

            // Плавающие стеклянные капсулы (чистая полупрозрачность со световым бликом)
            ApplyLiquidCapsule(_headerBar, 24f, elevationDp: 14f, isDense: true);
            ApplyLiquidCapsule(_playerBar, 28f, elevationDp: 20f, isDense: true);

            // Выдвижное стекло меню слева
            float sideR = 26f * _density;
            int strokePx = (int)Math.Max(1.5f, 1.2f * _density);
            var drawerBody = new GradientDrawable(
                GradientDrawable.Orientation.TopBottom,
                _isLightTheme
                    ? new int[] { Color.Argb(182, 255, 255, 255).ToArgb(), Color.Argb(156, 232, 240, 255).ToArgb() }
                    : new int[] { Color.Argb(172, 30, 35, 52).ToArgb(), Color.Argb(154, 15, 18, 30).ToArgb() });
            drawerBody.SetCornerRadii(new float[] { 0f, 0f, sideR, sideR, sideR, sideR, 0f, 0f });
            drawerBody.SetStroke(
                strokePx,
                _isLightTheme ? Color.Argb(215, 255, 255, 255) : Color.Argb(96, 255, 255, 255));

            var drawerSheen = new GradientDrawable(
                GradientDrawable.Orientation.TopBottom,
                new int[] { Color.Argb(_isLightTheme ? 120 : 48, 255, 255, 255).ToArgb(), Color.Transparent.ToArgb(), Color.Transparent.ToArgb() });
            drawerSheen.SetCornerRadii(new float[] { 0f, 0f, sideR, sideR, sideR, sideR, 0f, 0f });

            var drawerLayers = new LayerDrawable(new Drawable[] { drawerBody, drawerSheen });
            drawerLayers.SetLayerInset(1, 0, strokePx, strokePx, strokePx);
            _drawerPanel.Background = drawerLayers;
            if (OperatingSystem.IsAndroidVersionAtLeast(21))
            {
                _drawerPanel.Elevation = 24f * _density;
            }

            // Поля ввода и плашка статуса
            ApplyLiquidGlassField(_edtQuery, 16f);
            ApplyLiquidGlassField(_edtDrawerArtist, 16f);
            ApplyLiquidGlassField(_edtServerUrl, 16f);
            ApplyLiquidGlassField(_txtStatus, 14f);
            ApplyLiquidGlassField(_txtSettingsStatus, 18f);

            // Кнопки
            ApplyLiquidButton(_btnMenu, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnCloseDrawer, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnRefresh, isPrimary: true, radiusDp: 14f);
            ApplyLiquidButton(_btnSearch, isPrimary: true, radiusDp: 16f);
            ApplyLiquidButton(_btnPlayPause, isPrimary: true, radiusDp: 20f);
            ApplyLiquidButton(_btnPrev, isPrimary: false, radiusDp: 16f);
            ApplyLiquidButton(_btnNext, isPrimary: false, radiusDp: 16f);
            ApplyLiquidButton(_btnDrawerFindArtist, isPrimary: true, radiusDp: 14f);
            ApplyLiquidButton(_btnDrawerResetArtist, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnDrawerPlayer, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnDrawerSettings, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnSaveConnect, isPrimary: true, radiusDp: 16f);
            ApplyLiquidButton(_btnUseAdbLocal, isPrimary: false, radiusDp: 14f);
            ApplyLiquidButton(_btnBackToPlayer, isPrimary: false, radiusDp: 14f);

            _btnDrawerTheme.Text = _isLightTheme ? "Тема: Светлая" : "Тема: Тёмная";
            ApplyLiquidButton(_btnDrawerTheme, isPrimary: false, radiusDp: 14f);

            ApplyLiquidButton(_btnThemeDark, isPrimary: !_isLightTheme, radiusDp: 14f);
            ApplyLiquidButton(_btnThemeLight, isPrimary: _isLightTheme, radiusDp: 14f);

            UpdateModeButtons();
        }

        private void ApplyLiquidCapsule(View view, float radiusDp, float elevationDp, bool isDense = false)
        {
            float r = radiusDp * _density;
            int strokePx = (int)Math.Max(1, 1.2f * _density);

            int[] colors;
            if (isDense)
            {
                colors = _isLightTheme
                    ? new int[] { Color.Argb(242, 255, 255, 255).ToArgb(), Color.Argb(234, 240, 245, 255).ToArgb(), Color.Argb(240, 250, 252, 255).ToArgb() }
                    : new int[] { Color.Argb(240, 24, 28, 42).ToArgb(), Color.Argb(234, 14, 17, 27).ToArgb(), Color.Argb(238, 20, 24, 38).ToArgb() };
            }
            else
            {
                colors = _isLightTheme
                    ? new int[] { Color.Argb(182, 255, 255, 255).ToArgb(), Color.Argb(152, 236, 243, 255).ToArgb(), Color.Argb(168, 248, 251, 255).ToArgb() }
                    : new int[] { Color.Argb(168, 32, 37, 54).ToArgb(), Color.Argb(148, 16, 19, 30).ToArgb(), Color.Argb(162, 24, 28, 44).ToArgb() };
            }

            var glassBody = new GradientDrawable(GradientDrawable.Orientation.TopBottom, colors);
            glassBody.SetCornerRadius(r);
            glassBody.SetStroke(
                strokePx,
                _isLightTheme
                    ? Color.Argb(isDense ? 240 : 225, 255, 255, 255)
                    : Color.Argb(isDense ? 118 : 105, 255, 255, 255));

            var topSheen = new GradientDrawable(
                GradientDrawable.Orientation.TopBottom,
                new int[]
                {
            Color.Argb(_isLightTheme ? 140 : (isDense ? 46 : 68), 255, 255, 255).ToArgb(),
            Color.Transparent.ToArgb(),
            Color.Transparent.ToArgb()
                });
            topSheen.SetCornerRadius(r);

            var layers = new LayerDrawable(new Drawable[] { glassBody, topSheen });
            layers.SetLayerInset(1, strokePx, strokePx, strokePx, strokePx);

            view.Background = layers;
            if (OperatingSystem.IsAndroidVersionAtLeast(21))
            {
                view.Elevation = elevationDp * _density;
                view.OutlineProvider = ViewOutlineProvider.Background;
                view.ClipToOutline = true;
            }
        }

        private void ApplyLiquidGlassField(View view, float radiusDp)
        {
            float r = radiusDp * _density;
            int strokePx = (int)Math.Max(1, _density);

            var body = new GradientDrawable(
                GradientDrawable.Orientation.TopBottom,
                _isLightTheme
                    ? new int[] { Color.Argb(162, 255, 255, 255).ToArgb(), Color.Argb(132, 235, 241, 255).ToArgb() }
                    : new int[] { Color.Argb(135, 30, 35, 52).ToArgb(), Color.Argb(115, 16, 19, 32).ToArgb() });
            body.SetCornerRadius(r);
            body.SetStroke(strokePx, _isLightTheme ? Color.Argb(205, 255, 255, 255) : Color.Argb(82, 255, 255, 255));

            var sheen = new GradientDrawable(
                GradientDrawable.Orientation.TopBottom,
                new int[]
                {
                    Color.Argb(_isLightTheme ? 110 : 42, 255, 255, 255).ToArgb(),
                    Color.Transparent.ToArgb(),
                    Color.Transparent.ToArgb()
                });
            sheen.SetCornerRadius(r);

            var layers = new LayerDrawable(new Drawable[] { body, sheen });
            layers.SetLayerInset(1, strokePx, strokePx, strokePx, strokePx);
            view.Background = layers;
        }

        private void ApplyLiquidButton(Button btn, bool isPrimary, float radiusDp)
        {
            btn.BackgroundTintList = null;
            float r = radiusDp * _density;
            int strokePx = (int)Math.Max(1, _density);

            int[] fillColors;
            Color strokeColor;
            Color textColor;
            int sheenAlpha;

            if (_isLightTheme)
            {
                if (isPrimary)
                {
                    fillColors = new int[] { Color.Argb(228, 36, 42, 62).ToArgb(), Color.Argb(215, 18, 22, 34).ToArgb() };
                    strokeColor = Color.Argb(120, 255, 255, 255);
                    textColor = Color.Rgb(255, 255, 255);
                    sheenAlpha = 64;
                }
                else
                {
                    fillColors = new int[] { Color.Argb(175, 255, 255, 255).ToArgb(), Color.Argb(138, 230, 238, 252).ToArgb() };
                    strokeColor = Color.Argb(210, 255, 255, 255);
                    textColor = Color.Rgb(20, 24, 38);
                    sheenAlpha = 140;
                }
            }
            else
            {
                if (isPrimary)
                {
                    fillColors = new int[] { Color.Argb(236, 255, 255, 255).ToArgb(), Color.Argb(212, 224, 233, 248).ToArgb() };
                    strokeColor = Color.Argb(235, 255, 255, 255);
                    textColor = Color.Rgb(15, 18, 28);
                    sheenAlpha = 110;
                }
                else
                {
                    fillColors = new int[] { Color.Argb(118, 56, 62, 86).ToArgb(), Color.Argb(92, 30, 35, 52).ToArgb() };
                    strokeColor = Color.Argb(96, 255, 255, 255);
                    textColor = Color.Rgb(245, 247, 255);
                    sheenAlpha = 52;
                }
            }

            var body = new GradientDrawable(GradientDrawable.Orientation.TopBottom, fillColors);
            body.SetCornerRadius(r);
            body.SetStroke(strokePx, strokeColor);

            var sheen = new GradientDrawable(
                GradientDrawable.Orientation.TopBottom,
                new int[]
                {
                    Color.Argb(sheenAlpha, 255, 255, 255).ToArgb(),
                    Color.Transparent.ToArgb(),
                    Color.Transparent.ToArgb()
                });
            sheen.SetCornerRadius(r);

            var layers = new LayerDrawable(new Drawable[] { body, sheen });
            layers.SetLayerInset(1, strokePx, strokePx, strokePx, strokePx);
            btn.Background = layers;
            btn.SetTextColor(textColor);

            if (OperatingSystem.IsAndroidVersionAtLeast(21))
            {
                btn.Elevation = (isPrimary ? 8f : 4f) * _density;
                btn.OutlineProvider = ViewOutlineProvider.Background;
                btn.ClipToOutline = true;
            }
        }

        private static void AnimateLiquidTap(View view)
        {
            view.Animate()?.Cancel();
            view.ScaleX = 0.90f;
            view.ScaleY = 0.90f;
            view.Animate()?
                .ScaleX(1f)
                .ScaleY(1f)
                .SetDuration(240)
                .SetInterpolator(new OvershootInterpolator(2.1f))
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
                    StartProgressLoop();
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
            if (OperatingSystem.IsAndroidVersionAtLeast(37) &&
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
            if (!OperatingSystem.IsAndroidVersionAtLeast(23) || !IsPrivateLanUrl(baseUrl)) return;
            if (!System.Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri)) return;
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

        private void OpenDrawer()
        {
            _isDrawerOpen = true;
            _drawerOverlay.Visibility = ViewStates.Visible;
            _drawerPanel.RequestApplyInsets();

            float widthPx = _drawerPanel.Width > 0 ? _drawerPanel.Width : 294f * _density;
            _drawerPanel.Animate()?.Cancel();
            _drawerScrim.Animate()?.Cancel();
            _mainContent.Animate()?.Cancel();

            _drawerPanel.TranslationX = -widthPx;
            _drawerScrim.Alpha = 0f;

            if (OperatingSystem.IsAndroidVersionAtLeast(31))
            {
                _mainContent.SetRenderEffect(RenderEffect.CreateBlurEffect(24f, 24f, Shader.TileMode.Clamp!));
            }

            _drawerScrim.Animate()?
                .Alpha(1f)
                .SetDuration(260)
                .SetInterpolator(new DecelerateInterpolator(1.5f))
                .Start();

            _drawerPanel.Animate()?
                .TranslationX(0f)
                .SetDuration(290)
                .SetInterpolator(new DecelerateInterpolator(2.0f))
                .Start();

            _mainContent.Animate()?
                .ScaleX(0.95f)
                .ScaleY(0.95f)
                .SetDuration(280)
                .SetInterpolator(new DecelerateInterpolator(1.7f))
                .Start();
        }

        private void CloseDrawer()
        {
            _isDrawerOpen = false;
            float widthPx = _drawerPanel.Width > 0 ? _drawerPanel.Width : 294f * _density;

            _drawerPanel.Animate()?.Cancel();
            _drawerScrim.Animate()?.Cancel();
            _mainContent.Animate()?.Cancel();

            if (OperatingSystem.IsAndroidVersionAtLeast(31))
            {
                _mainContent.SetRenderEffect(null);
            }

            _drawerScrim.Animate()?
                .Alpha(0f)
                .SetDuration(210)
                .SetInterpolator(new DecelerateInterpolator(1.4f))
                .Start();

            _drawerPanel.Animate()?
                .TranslationX(-widthPx)
                .SetDuration(230)
                .SetInterpolator(new DecelerateInterpolator(1.7f))
                .Start();

            _mainContent.Animate()?
                .ScaleX(1f)
                .ScaleY(1f)
                .SetDuration(230)
                .SetInterpolator(new DecelerateInterpolator(1.6f))
                .Start();

            _handler?.PostDelayed(() =>
            {
                if (!_isDrawerOpen)
                {
                    _drawerOverlay.Visibility = ViewStates.Gone;
                }
            }, 240);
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

        private void ShowPlayerTab(bool animate = true)
        {
            bool wasHidden = _tabPlayer.Visibility != ViewStates.Visible;
            _tabPlayer.Visibility = ViewStates.Visible;
            _playerSearchSection.Visibility = ViewStates.Visible;
            _tabSettings.Visibility = ViewStates.Gone;
            _txtHeaderTitle.Text = string.IsNullOrEmpty(_selectedArtist) ? "Wave" : _selectedArtist;
            _btnRefresh.Visibility = ViewStates.Visible;
            SyncScrollPadding();

            if (animate && wasHidden)
            {
                AnimateTabIn(_tabPlayer);
            }
        }

        private void ShowSettingsTab(bool animate = true)
        {
            bool wasHidden = _tabSettings.Visibility != ViewStates.Visible;
            _tabPlayer.Visibility = ViewStates.Gone;
            _playerSearchSection.Visibility = ViewStates.Gone;
            _tabSettings.Visibility = ViewStates.Visible;
            _txtHeaderTitle.Text = "Настройки";
            _btnRefresh.Visibility = ViewStates.Gone;
            _settingsInner.RequestApplyInsets();
            SyncScrollPadding();

            if (animate && wasHidden)
            {
                AnimateTabIn(_tabSettings);
            }
        }

        private void AnimateTabIn(View view)
        {
            view.Animate()?.Cancel();
            view.Alpha = 0f;
            view.TranslationY = 16f * _density;
            view.Animate()?
                .Alpha(1f)
                .TranslationY(0f)
                .SetDuration(260)
                .SetInterpolator(new DecelerateInterpolator(1.8f))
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
            ApplyLiquidButton(_btnShuffle, isPrimary: _isShuffle, radiusDp: 13f);

            bool repeatActive = _repeatMode != RepeatMode.Off;
            _btnRepeat.Text = _repeatMode switch
            {
                RepeatMode.All => "Повтор: Все",
                RepeatMode.One => "Повтор: 1 трек",
                _ => "Повтор: Выкл"
            };
            ApplyLiquidButton(_btnRepeat, isPrimary: repeatActive, radiusDp: 13f);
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

                _listTracks.Alpha = 0f;
                _listTracks.Animate()?
                    .Alpha(1f)
                    .SetDuration(260)
                    .SetInterpolator(new DecelerateInterpolator(1.6f))
                    .Start();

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
                string err = $"Тайм-аут подключения к {baseUrl}. Проверьте сеть и адрес сервера.";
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

        private static List<ArtistEntry> BuildArtistIndex(List<StreamTrack> tracks)
        {
            var result = new List<ArtistEntry>
            {
                new ArtistEntry
                {
                    Name = "",
                    Count = tracks.Count,
                    IsAllItem = true
                }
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

            _trackAdapter.SetActiveTrackId(_service?.CurrentTrackId ?? "");
            _trackAdapter.NotifyDataSetChanged();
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
            _backdrop.StopAmbient();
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