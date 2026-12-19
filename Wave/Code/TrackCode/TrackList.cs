using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using Android.Text;
using Android.Util;
using Android.Views;
using Android.Widget;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;

using Wave.Code;
using Wave.Code.Crypto;
using Wave.GeneralStructedClasses;

namespace Wave.Code.TrackCode
{
    internal sealed class TrackListAdapter : BaseAdapter<StreamTrack>
    {
        private readonly Context _context;
        private readonly IList<StreamTrack> _items;
        private readonly float _density;
        private readonly LiquidBackdropController? _glassController;
        private readonly Handler _mainHandler = new(Looper.MainLooper!);
        private readonly HttpClient _coverHttp = new(new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(5),
            PooledConnectionLifetime = TimeSpan.FromSeconds(45),
            PooledConnectionIdleTimeout = TimeSpan.FromSeconds(20),
            AutomaticDecompression = System.Net.DecompressionMethods.All,
            UseProxy = false
        })
        {
            Timeout = TimeSpan.FromSeconds(12)
        };
        private readonly LruCache _coverCache = new(64);
        private readonly ConcurrentDictionary<string, byte> _loadingCovers = new();

        private readonly Drawable.ConstantState _darkGlassNormal;
        private readonly Drawable.ConstantState _darkGlassActive;
        private readonly Drawable.ConstantState _lightGlassNormal;
        private readonly Drawable.ConstantState _lightGlassActive;

        private readonly Drawable.ConstantState _darkSolidNormal;
        private readonly Drawable.ConstantState _darkSolidActive;
        private readonly Drawable.ConstantState _lightSolidNormal;
        private readonly Drawable.ConstantState _lightSolidActive;

        private readonly Drawable.ConstantState _darkCoverPlaceholder;
        private readonly Drawable.ConstantState _lightCoverPlaceholder;

        private string _activeTrackId = "";
        private string _serverBaseUrl = "";
        private string _deviceId = "";
        private string? _streamToken;
        private bool _isPlaying;
        private bool _isUiActive = true;
        private bool _isLight;
        private bool _isGlassEnabled = true;
        private MiniSoundWaveView? _activeWaveView;

        public TrackListAdapter(
            Context context,
            IList<StreamTrack> items,
            float density,
            LiquidBackdropController? glassController = null)
        {
            _context = context;
            _items = items;
            _density = density;
            _glassController = glassController;

            _darkGlassNormal = BuildRowDrawable(false, false, true).GetConstantState()!;
            _darkGlassActive = BuildRowDrawable(false, true, true).GetConstantState()!;
            _lightGlassNormal = BuildRowDrawable(true, false, true).GetConstantState()!;
            _lightGlassActive = BuildRowDrawable(true, true, true).GetConstantState()!;

            _darkSolidNormal = BuildRowDrawable(false, false, false).GetConstantState()!;
            _darkSolidActive = BuildRowDrawable(false, true, false).GetConstantState()!;
            _lightSolidNormal = BuildRowDrawable(true, false, false).GetConstantState()!;
            _lightSolidActive = BuildRowDrawable(true, true, false).GetConstantState()!;

            _darkCoverPlaceholder = BuildCoverPlaceholder(false).GetConstantState()!;
            _lightCoverPlaceholder = BuildCoverPlaceholder(true).GetConstantState()!;
        }

        public void SetServerConfig(string serverBaseUrl, string deviceId, string? streamToken)
        {
            string normalized = WaveStreamCrypto.NormalizeBaseUrl(serverBaseUrl);
            if (_serverBaseUrl != normalized || _deviceId != deviceId || _streamToken != streamToken)
            {
                _serverBaseUrl = normalized;
                _deviceId = deviceId;
                _streamToken = streamToken;
            }
        }

        public void ClearCoverCache()
        {
            _coverCache.EvictAll();
            _loadingCovers.Clear();
            NotifyDataSetChanged();
        }

        public void UpdateTrackLike(string trackId, bool isLiked, int likeCount)
        {
            if (string.IsNullOrWhiteSpace(trackId)) return;
            bool changed = false;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == trackId)
                {
                    _items[i].IsLiked = isLiked;
                    _items[i].LikeCount = Math.Max(0, likeCount);
                    changed = true;
                }
            }
            if (changed) NotifyDataSetChanged();
        }

        private GradientDrawable BuildCoverPlaceholder(bool isLight)
        {
            var colors = isLight
                ? new[] { Color.Rgb(218, 228, 246).ToArgb(), Color.Rgb(196, 210, 236).ToArgb() }
                : new[] { Color.Rgb(42, 48, 70).ToArgb(), Color.Rgb(28, 33, 50).ToArgb() };
            var g = new GradientDrawable(GradientDrawable.Orientation.TlBr, colors);
            g.SetCornerRadius(10f * _density);
            g.SetStroke(
                (int)Math.Max(1, _density * 0.75f),
                isLight ? Color.Argb(90, 255, 255, 255) : Color.Argb(48, 255, 255, 255));
            return g;
        }

        private GradientDrawable BuildRowDrawable(bool isLight, bool isActive, bool isGlass)
        {
            int[] colors;
            Color stroke;

            if (isGlass)
            {
                colors = isLight
                    ? (isActive
                        ? new[] { Color.Argb(128, 255, 255, 255).ToArgb(), Color.Argb(88, 214, 232, 255).ToArgb() }
                        : new[] { Color.Argb(74, 255, 255, 255).ToArgb(), Color.Argb(42, 236, 244, 255).ToArgb() })
                    : (isActive
                        ? new[] { Color.Argb(54, 255, 255, 255).ToArgb(), Color.Argb(24, 170, 206, 255).ToArgb() }
                        : new[] { Color.Argb(22, 255, 255, 255).ToArgb(), Color.Argb(8, 255, 255, 255).ToArgb() });

                stroke = isLight
                    ? (isActive ? Color.Argb(165, 82, 116, 198) : Color.Argb(148, 255, 255, 255))
                    : (isActive ? Color.Argb(132, 212, 230, 255) : Color.Argb(44, 255, 255, 255));
            }
            else
            {
                colors = isLight
                    ? (isActive
                        ? new[] { Color.Rgb(234, 242, 255).ToArgb(), Color.Rgb(220, 232, 252).ToArgb() }
                        : new[] { Color.Rgb(255, 255, 255).ToArgb(), Color.Rgb(245, 248, 253).ToArgb() })
                    : (isActive
                        ? new[] { Color.Rgb(42, 49, 72).ToArgb(), Color.Rgb(32, 38, 56).ToArgb() }
                        : new[] { Color.Rgb(24, 27, 38).ToArgb(), Color.Rgb(19, 22, 32).ToArgb() });

                stroke = isLight
                    ? (isActive ? Color.Rgb(120, 150, 215) : Color.Rgb(218, 226, 240))
                    : (isActive ? Color.Rgb(92, 112, 158) : Color.Rgb(40, 46, 66));
            }

            var body = new GradientDrawable(GradientDrawable.Orientation.TopBottom, colors);
            body.SetCornerRadius(16f * _density);
            body.SetStroke((int)Math.Max(1, _density), stroke);
            return body;
        }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
            NotifyDataSetChanged();
        }

        public void SetGlassEnabled(bool enabled)
        {
            if (_isGlassEnabled == enabled) return;
            _isGlassEnabled = enabled;
            NotifyDataSetChanged();
        }

        public void SetUiActive(bool isUiActive)
        {
            if (_isUiActive == isUiActive) return;
            _isUiActive = isUiActive;
            _activeWaveView?.SetAnimating(_isPlaying && _isUiActive);
        }

        public void ResetRowTransforms(ListView listView)
        {
            int count = listView.ChildCount;
            for (int i = 0; i < count; i++)
            {
                var child = listView.GetChildAt(i);
                if (child == null) continue;
                child.Animate()?.Cancel();
                child.Alpha = 1f;
                child.ScaleX = 1f;
                child.ScaleY = 1f;
                child.TranslationY = 0f;
            }
        }

        public void SetPlaybackState(string trackId, bool isPlaying, bool notify = true)
        {
            bool trackChanged = _activeTrackId != trackId;
            bool playChanged = _isPlaying != isPlaying;
            _activeTrackId = trackId;
            _isPlaying = isPlaying;

            if (trackChanged)
            {
                if (notify) NotifyDataSetChanged();
            }
            else if (playChanged)
            {
                _activeWaveView?.SetAnimating(_isPlaying && _isUiActive);
            }
        }

        public override StreamTrack this[int position] => _items[position];
        public override int Count => _items.Count;
        public override long GetItemId(int position) => position;

        public override View GetView(int position, View? convertView, ViewGroup? parent)
        {
            LinearLayout row;
            TrackViewHolder holder;

            if (convertView is LinearLayout existing && existing.Tag is TrackViewHolder vh)
            {
                row = existing;
                holder = vh;
            }
            else
            {
                row = new LinearLayout(_context)
                {
                    Orientation = Android.Widget.Orientation.Horizontal
                };
                row.SetGravity(GravityFlags.CenterVertical);
                int padH = (int)(12 * _density);
                int padV = (int)(10 * _density);
                row.SetPadding(padH, padV, (int)(14 * _density), padV);

                int coverSize = (int)(44 * _density);
                var coverView = new ImageView(_context);
                coverView.SetScaleType(ImageView.ScaleType.CenterCrop);
                coverView.ClipToOutline = true;
                coverView.OutlineProvider = new RoundedRectOutlineProvider(10f * _density);
                var coverLp = new LinearLayout.LayoutParams(coverSize, coverSize);
                coverLp.RightMargin = (int)(12 * _density);
                coverView.LayoutParameters = coverLp;

                var textColumn = new LinearLayout(_context)
                {
                    Orientation = Android.Widget.Orientation.Vertical,
                    LayoutParameters = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
                };

                var titleRow = new LinearLayout(_context)
                {
                    Orientation = Android.Widget.Orientation.Horizontal
                };
                titleRow.SetGravity(GravityFlags.CenterVertical);

                var waveView = new MiniSoundWaveView(_context, _density)
                {
                    Visibility = ViewStates.Gone
                };
                var waveLp = new LinearLayout.LayoutParams((int)(18 * _density), (int)(15 * _density));
                waveLp.RightMargin = (int)(8 * _density);
                waveView.LayoutParameters = waveLp;

                var txtTitle = new TextView(_context)
                {
                    TextSize = 15f,
                    LayoutParameters = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
                };
                txtTitle.SetTypeface(null, TypefaceStyle.Bold);
                txtTitle.SetSingleLine(true);
                txtTitle.Ellipsize = TextUtils.TruncateAt.End;

                titleRow.AddView(waveView);
                titleRow.AddView(txtTitle);

                var txtSub = new TextView(_context) { TextSize = 13f };
                txtSub.SetSingleLine(true);
                txtSub.Ellipsize = TextUtils.TruncateAt.End;
                txtSub.SetPadding(0, (int)(2 * _density), 0, 0);

                textColumn.AddView(titleRow);
                textColumn.AddView(txtSub);

                var likeBadge = new TextView(_context)
                {
                    TextSize = 12f,
                    Visibility = ViewStates.Gone,
                    Gravity = GravityFlags.Center
                };
                likeBadge.SetTypeface(null, TypefaceStyle.Bold);
                var badgeLp = new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.WrapContent,
                    ViewGroup.LayoutParams.WrapContent);
                badgeLp.LeftMargin = (int)(8 * _density);
                likeBadge.LayoutParameters = badgeLp;
                likeBadge.SetPadding((int)(7 * _density), (int)(3 * _density), (int)(7 * _density), (int)(3 * _density));

                row.AddView(coverView);
                row.AddView(textColumn);
                row.AddView(likeBadge);

                holder = new TrackViewHolder(coverView, waveView, txtTitle, txtSub, likeBadge)
                {
                    HostRow = row
                };
                if (_glassController != null)
                {
                    var trackGlass = new LiquidTrackGlassDrawable(row, _glassController, _density, 16f);
                    row.Background = trackGlass;
                    holder.Glass = trackGlass;
                }
                row.Tag = holder;
            }

            row.Animate()?.Cancel();
            row.Alpha = 1f;
            row.ScaleX = 1f;
            row.ScaleY = 1f;
            row.TranslationY = 0f;

            var item = _items[position];
            bool isActive = !string.IsNullOrEmpty(_activeTrackId) && item.Id == _activeTrackId;

            holder.Title.Text = item.Title;
            holder.Sub.Text = string.IsNullOrWhiteSpace(item.Folder)
                ? item.Artist
                : $"{item.Artist}  •  {item.Folder}";

            if (isActive)
            {
                _activeWaveView = holder.Wave;
                holder.Wave.Visibility = ViewStates.Visible;
                holder.Wave.SetBarColor(_isLight ? Color.Rgb(42, 74, 158) : Color.Rgb(168, 210, 255));
                holder.Wave.SetAnimating(_isPlaying && _isUiActive);
            }
            else
            {
                if (_activeWaveView == holder.Wave)
                {
                    _activeWaveView = null;
                }
                holder.Wave.SetAnimating(false);
                holder.Wave.Visibility = ViewStates.Gone;
            }

            if (item.IsLiked || item.LikeCount > 0)
            {
                holder.LikeBadge.Visibility = ViewStates.Visible;
                holder.LikeBadge.Text = item.LikeCount > 0 ? $"♥ {item.LikeCount}" : "♥";
                if (!holder.HasBound || holder.LastLiked != item.IsLiked || holder.LastLight != _isLight || holder.LastLikeCount != item.LikeCount)
                {
                    var badgeBg = new GradientDrawable();
                    badgeBg.SetCornerRadius(10f * _density);
                    if (item.IsLiked)
                    {
                        badgeBg.SetColor(_isLight ? Color.Argb(34, 228, 44, 92) : Color.Argb(46, 255, 74, 120));
                        badgeBg.SetStroke((int)Math.Max(1, _density * 0.75f), _isLight ? Color.Argb(110, 228, 44, 92) : Color.Argb(120, 255, 102, 146));
                        holder.LikeBadge.SetTextColor(_isLight ? Color.Rgb(200, 32, 78) : Color.Rgb(255, 128, 162));
                    }
                    else
                    {
                        badgeBg.SetColor(_isLight ? Color.Argb(24, 42, 54, 88) : Color.Argb(32, 255, 255, 255));
                        holder.LikeBadge.SetTextColor(_isLight ? Color.Rgb(76, 84, 108) : Color.Rgb(192, 198, 220));
                    }
                    holder.LikeBadge.Background = badgeBg;
                    holder.LastLiked = item.IsLiked;
                    holder.LastLikeCount = item.LikeCount;
                }
            }
            else
            {
                holder.LikeBadge.Visibility = ViewStates.Gone;
                holder.LastLiked = false;
                holder.LastLikeCount = 0;
            }

            BindCover(holder, item);

            if (!holder.HasBound || holder.LastActive != isActive || holder.LastLight != _isLight || holder.LastGlass != _isGlassEnabled)
            {
                holder.HasBound = true;
                holder.LastActive = isActive;
                holder.LastLight = _isLight;
                holder.LastGlass = _isGlassEnabled;

                if (_isLight)
                {
                    holder.Title.SetTextColor(isActive ? Color.Rgb(12, 16, 28) : Color.Rgb(22, 26, 40));
                    holder.Sub.SetTextColor(isActive ? Color.Rgb(52, 60, 84) : Color.Rgb(76, 84, 108));
                }
                else
                {
                    holder.Title.SetTextColor(Color.Rgb(255, 255, 255));
                    holder.Sub.SetTextColor(isActive ? Color.Rgb(224, 230, 248) : Color.Rgb(192, 198, 220));
                }

                if (holder.Glass != null)
                {
                    holder.Glass.SetState(_isLight, isActive, _isGlassEnabled);
                }
                else
                {
                    var state = _isLight
                        ? (_isGlassEnabled
                            ? (isActive ? _lightGlassActive : _lightGlassNormal)
                            : (isActive ? _lightSolidActive : _lightSolidNormal))
                        : (_isGlassEnabled
                            ? (isActive ? _darkGlassActive : _darkGlassNormal)
                            : (isActive ? _darkSolidActive : _darkSolidNormal));
                    row.Background = state.NewDrawable(_context.Resources);
                }
            }

            return row;
        }

        private void BindCover(TrackViewHolder holder, StreamTrack item)
        {
            string fullUrl = ResolveCoverUrl(item.CoverUrl);
            if (string.IsNullOrEmpty(fullUrl))
            {
                holder.BoundCoverKey = "";
                holder.Cover.SetImageDrawable(null);
                holder.Cover.Background = (_isLight ? _lightCoverPlaceholder : _darkCoverPlaceholder)
                    .NewDrawable(_context.Resources);
                return;
            }

            if (holder.BoundCoverKey == fullUrl && holder.Cover.Drawable != null)
            {
                return;
            }

            holder.BoundCoverKey = fullUrl;

            if (_coverCache.Get(fullUrl) is Bitmap cached && !cached.IsRecycled)
            {
                holder.Cover.Background = null;
                holder.Cover.SetImageBitmap(cached);
                return;
            }

            holder.Cover.SetImageDrawable(null);
            holder.Cover.Background = (_isLight ? _lightCoverPlaceholder : _darkCoverPlaceholder)
                .NewDrawable(_context.Resources);

            if (!_loadingCovers.TryAdd(fullUrl, 1))
            {
                return;
            }

            string deviceId = _deviceId;
            string? streamToken = _streamToken;
            string? sessionId = WaveStreamCrypto.CurrentSession?.SessionId;

            _ = Task.Run(async () =>
            {
                try
                {
                    using var req = new HttpRequestMessage(HttpMethod.Get, fullUrl);
                    WaveStreamCrypto.AttachClientHeaders(req, deviceId, streamToken, sessionId);

                    using var resp = await _coverHttp.SendAsync(req).ConfigureAwait(false);
                    if (!resp.IsSuccessStatusCode) return;

                    byte[] bytes = await resp.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                    if (bytes.Length == 0) return;

                    var opts = new BitmapFactory.Options { InSampleSize = 1 };
                    Bitmap? bmp = BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length, opts);
                    if (bmp == null) return;

                    _coverCache.Put(fullUrl, bmp);

                    _mainHandler.Post(() =>
                    {
                        if (holder.BoundCoverKey == fullUrl && !bmp.IsRecycled)
                        {
                            holder.Cover.Background = null;
                            holder.Cover.SetImageBitmap(bmp);
                        }
                    });
                }
                catch
                {
                    // оставляем плейсхолдер
                }
                finally
                {
                    _loadingCovers.TryRemove(fullUrl, out _);
                }
            });
        }

        private string ResolveCoverUrl(string coverUrl)
        {
            if (string.IsNullOrWhiteSpace(coverUrl)) return "";
            if (coverUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || coverUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return coverUrl;
            }
            if (string.IsNullOrEmpty(_serverBaseUrl)) return "";
            return coverUrl.StartsWith('/')
                ? _serverBaseUrl + coverUrl
                : $"{_serverBaseUrl}/{coverUrl}";
        }

        private sealed class RoundedRectOutlineProvider : ViewOutlineProvider
        {
            private readonly float _radius;

            public RoundedRectOutlineProvider(float radius)
            {
                _radius = radius;
            }

            public override void GetOutline(View? view, Outline? outline)
            {
                if (view == null || outline == null) return;
                outline.SetRoundRect(0, 0, view.Width, view.Height, _radius);
            }
        }
    }
}