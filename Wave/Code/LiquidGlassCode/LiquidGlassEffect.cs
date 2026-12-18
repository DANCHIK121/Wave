using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Wave.Code.LiquidGlassCode;

namespace Wave.Code
{
    internal enum LiquidGlassStyle
    {
        Clear = 0,
        Player = 1,
        Dense = 2,
        Button = 3
    }

    [Flags]
    internal enum LiquidGlassDockEdges
    {
        None = 0,
        Left = 1,
        Right = 2,
        Bottom = 4
    }

    internal static class LiquidGlassShaders
    {
        public const string LiquidGlassAgsl = @"
uniform shader backdrop;
uniform float4 uBounds;
uniform float2 uRadii;
uniform float2 uBottomRadii;
uniform float4 uDockEdges;
uniform float uRefractionHeight;
uniform float uRefractionAmount;
uniform float uDispersion;
uniform float uVibrancy;
uniform float4 uTintColor;
uniform float uHighlightStrength;
uniform float uBorderWidth;
uniform float uEdgeSoftness;
uniform float uInnerGlowWidth;

float selectCornerRadius(float2 p, float2 topR, float2 botR, float2 halfSize) {
    float r = (p.y < 0.0)
        ? ((p.x < 0.0) ? topR.x : topR.y)
        : ((p.x < 0.0) ? botR.x : botR.y);
    return clamp(r, 0.0, min(halfSize.x, halfSize.y));
}

float sdRoundedRect(float2 p, float2 halfSize, float radius) {
    float2 q = abs(p) - halfSize + radius;
    return min(max(q.x, q.y), 0.0) + length(max(q, 0.0)) - radius;
}

float2 sdNormal(float2 p, float2 halfSize, float radius) {
    float2 q = abs(p) - halfSize + radius;
    float2 s = float2(p.x >= 0.0 ? 1.0 : -1.0, p.y >= 0.0 ? 1.0 : -1.0);
    if (q.x > 0.0 && q.y > 0.0) {
        return normalize(q) * s;
    } else if (q.x > q.y) {
        return float2(s.x, 0.0);
    } else {
        return float2(0.0, s.y);
    }
}

half4 main(float2 coord) {
    float2 size = uBounds.zw - uBounds.xy;
    float2 halfSize = size * 0.5;
    float2 center = uBounds.xy + halfSize;
    float2 p = coord - center;

    float2 maxTopR = min(uRadii, float2(min(halfSize.x, halfSize.y)));
    float radius = selectCornerRadius(p, uRadii, uBottomRadii, halfSize);
    float sd = sdRoundedRect(p, halfSize, radius);
    if (sd > 0.75) {
        return half4(0.0);
    }

    float depth = max(-sd, 0.0);
    float2 normal = sdNormal(p, halfSize, radius);

    // Маска примыкающих краёв экрана: убирает только альфа-щель на прямых боковых/нижнем краях,
    // но не обрезает контурный блик на переходе в скругление.
    float leftSide = uDockEdges.x * step(coord.x, center.x) * smoothstep(uBounds.y + maxTopR.x - 1.5, uBounds.y + maxTopR.x + 1.5, coord.y);
    float rightSide = uDockEdges.y * step(center.x, coord.x) * smoothstep(uBounds.y + maxTopR.y - 1.5, uBounds.y + maxTopR.y + 1.5, coord.y);
    float bottomSide = uDockEdges.z * step(center.y, coord.y);
    float dockAlpha = clamp(max(max(leftSide, rightSide), bottomSide), 0.0, 1.0);

    float t = clamp(1.0 - depth / max(uRefractionHeight, 1.0), 0.0, 1.0);
    float lensCurve = pow(max(t, 0.0001), 1.65);
    float2 offset = normal * (lensCurve * uRefractionAmount);

    float3 refracted = float3(
        float(backdrop.eval(coord - offset * (1.0 + uDispersion)).r),
        float(backdrop.eval(coord - offset).g),
        float(backdrop.eval(coord - offset * (1.0 - uDispersion)).b)
    );

    float lum = dot(refracted, float3(0.2126, 0.7152, 0.0722));
    float3 vibrant = mix(float3(lum), refracted, uVibrancy);
    float3 glass = mix(vibrant, uTintColor.rgb, uTintColor.a);

    float uniformContour = uDockEdges.w;
    float topSheen = clamp(1.0 - (coord.y - uBounds.y) / max(size.y, 1.0), 0.0, 1.0);
    glass += float3(pow(topSheen, 2.2) * 0.055 * uHighlightStrength * (1.0 - uniformContour));

    float outerFade = smoothstep(0.0, max(uEdgeSoftness * 1.15, 1.0), depth);
    float effectiveOuterFade = mix(outerFade, 0.62, dockAlpha);

    float softBevel = (1.0 - smoothstep(0.0, max(uInnerGlowWidth, 1.0), depth)) * effectiveOuterFade;
    float fineRim = (1.0 - smoothstep(0.0, max(uBorderWidth, 1.0), depth)) * effectiveOuterFade;

    float dirLight = pow(max(abs(dot(normal, normalize(float2(-0.58, -0.81)))), 0.0001), 1.5);
    float lightWeight = mix(dirLight, 0.72, uniformContour);

    float specBevelWeight = mix(0.28 + 0.72 * lightWeight, 0.78, uniformContour);
    float specRimWeight = mix(0.14 + 0.86 * lightWeight, 0.72, uniformContour);

    float specular = (softBevel * specBevelWeight * 0.55 + fineRim * specRimWeight * 0.45) * uHighlightStrength;
    glass = clamp(glass + float3(specular), 0.0, 1.0);

    float aa = 1.0 - smoothstep(-max(uEdgeSoftness, 0.6), 0.5, sd);
    aa = mix(aa, 1.0, dockAlpha);
    return half4(glass * aa, aa);
}";
    }

    internal sealed class LiquidBackdropController : Java.Lang.Object, ViewTreeObserver.IOnPreDrawListener
    {
        private readonly View _rootView;
        private readonly View _backdropView;
        private readonly View _tabPlayer;
        private readonly View _listTracks;
        private readonly View _drawerOverlay;
        private readonly View _drawerPanel;
        private readonly View _listArtists;
        private readonly List<LiquidGlassDrawable> _targets = new();
        private readonly int[] _rootLoc = new int[2];
        private readonly int[] _childLoc = new int[2];

        private RenderNode? _backdropNode;
        private RenderNode? _drawerBackdropNode;
        private int _lastW;
        private int _lastH;
        private bool _isAttached;
        private bool _isCapturingBackdrop;
        private bool _glassEnabled = true;

        public LiquidBackdropController(
            View rootView,
            View backdropView,
            View tabPlayer,
            View listTracks,
            View drawerOverlay,
            View drawerPanel,
            View listArtists)
        {
            _rootView = rootView;
            _backdropView = backdropView;
            _tabPlayer = tabPlayer;
            _listTracks = listTracks;
            _drawerOverlay = drawerOverlay;
            _drawerPanel = drawerPanel;
            _listArtists = listArtists;

            if (OperatingSystem.IsAndroidVersionAtLeast(29))
            {
                _backdropNode = new RenderNode("WaveLiquidBackdrop");
                _drawerBackdropNode = new RenderNode("WaveLiquidDrawerBackdrop");
            }

            _rootView.ViewTreeObserver?.AddOnPreDrawListener(this);
            _isAttached = true;
        }

        public View RootView => _rootView;
        public bool IsCapturingBackdrop => _isCapturingBackdrop;
        public bool IsGlassEnabled => _glassEnabled;
        public bool HasBackdrop =>
            _glassEnabled &&
            OperatingSystem.IsAndroidVersionAtLeast(33) &&
            _backdropNode != null &&
            _backdropNode.HasDisplayList &&
            _lastW > 0 &&
            _lastH > 0;

        public Bitmap? GetBackdropBitmap(out int version)
        {
            if (_backdropView is LiquidBackdropView lbv)
            {
                version = lbv.BackdropVersion;
                return lbv.CachedBitmap;
            }
            version = 0;
            return null;
        }

        public void SetGlassEnabled(bool enabled)
        {
            if (_glassEnabled == enabled) return;
            _glassEnabled = enabled;
            foreach (var target in _targets)
            {
                target.SetGlassEnabled(enabled);
            }
            InvalidateGlass();
        }

        public void Register(LiquidGlassDrawable drawable)
        {
            if (!_targets.Contains(drawable))
            {
                _targets.Add(drawable);
            }
        }

        public void InvalidateGlass()
        {
            foreach (var target in _targets)
            {
                target.InvalidateHost();
            }

            if (_tabPlayer.Visibility == ViewStates.Visible && _listTracks is ViewGroup vg)
            {
                int count = vg.ChildCount;
                for (int i = 0; i < count; i++)
                {
                    vg.GetChildAt(i)?.Invalidate();
                }
            }

            if (_drawerOverlay.Visibility == ViewStates.Visible && _listArtists is ViewGroup avg)
            {
                int count = avg.ChildCount;
                for (int i = 0; i < count; i++)
                {
                    avg.GetChildAt(i)?.Invalidate();
                }
            }
        }

        public RenderNode? GetBackdropNode(bool forDrawer)
        {
            if (forDrawer && _drawerBackdropNode != null && _drawerBackdropNode.HasDisplayList)
            {
                return _drawerBackdropNode;
            }
            return _backdropNode;
        }

        public bool OnPreDraw()
        {
            if (!_glassEnabled || !OperatingSystem.IsAndroidVersionAtLeast(33) || _isCapturingBackdrop)
            {
                return true;
            }

            int w = _rootView.Width;
            int h = _rootView.Height;
            if (w <= 0 || h <= 0 || _backdropNode == null) return true;

            _lastW = w;
            _lastH = h;
            _rootView.GetLocationInWindow(_rootLoc);

            _isCapturingBackdrop = true;
            bool isRecordingBackdrop = false;
            bool isRecordingDrawerBackdrop = false;
            try
            {
                _backdropNode.SetPosition(0, 0, w, h);
                var rc = _backdropNode.BeginRecording(w, h);
                isRecordingBackdrop = true;

                // Захватываем только элементы БЕЗ LiquidGlassDrawable (RenderNode), чтобы исключить цикл.
                DrawViewAtOffset(rc, _backdropView);
                if (_tabPlayer.Visibility == ViewStates.Visible)
                {
                    DrawViewAtOffset(rc, _listTracks);
                }

                _backdropNode.EndRecording();
                isRecordingBackdrop = false;

                if (_drawerBackdropNode != null && _drawerOverlay.Visibility == ViewStates.Visible)
                {
                    _drawerBackdropNode.SetPosition(0, 0, w, h);
                    var drc = _drawerBackdropNode.BeginRecording(w, h);
                    isRecordingDrawerBackdrop = true;

                    DrawViewAtOffset(drc, _backdropView);
                    if (_tabPlayer.Visibility == ViewStates.Visible)
                    {
                        DrawViewAtOffset(drc, _listTracks);
                    }
                    if (_drawerPanel.Visibility == ViewStates.Visible && _listArtists.Visibility == ViewStates.Visible)
                    {
                        DrawViewAtOffset(drc, _listArtists);
                    }

                    _drawerBackdropNode.EndRecording();
                    isRecordingDrawerBackdrop = false;
                }
            }
            catch { }
            finally
            {
                if (isRecordingBackdrop)
                {
                    try { _backdropNode.EndRecording(); } catch { }
                }
                if (isRecordingDrawerBackdrop && _drawerBackdropNode != null)
                {
                    try { _drawerBackdropNode.EndRecording(); } catch { }
                }
                _isCapturingBackdrop = false;
            }

            return true;
        }

        private void DrawViewAtOffset(Canvas canvas, View view)
        {
            if (view.Visibility != ViewStates.Visible || view.Width <= 0 || view.Height <= 0) return;

            view.GetLocationInWindow(_childLoc);
            float dx = _childLoc[0] - _rootLoc[0];
            float dy = _childLoc[1] - _rootLoc[1];

            canvas.Save();
            canvas.Translate(dx, dy);
            if (MathF.Abs(view.ScaleX - 1f) > 0.001f || MathF.Abs(view.ScaleY - 1f) > 0.001f)
            {
                canvas.Scale(view.ScaleX, view.ScaleY, view.PivotX, view.PivotY);
            }
            view.Draw(canvas);
            canvas.Restore();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _isAttached)
            {
                _isAttached = false;
                try
                {
                    if (_rootView.ViewTreeObserver?.IsAlive == true)
                    {
                        _rootView.ViewTreeObserver.RemoveOnPreDrawListener(this);
                    }
                }
                catch { }
                _targets.Clear();

                if (OperatingSystem.IsAndroidVersionAtLeast(29))
                {
                    _backdropNode?.DiscardDisplayList();
                    _backdropNode?.Dispose();
                    _backdropNode = null;

                    _drawerBackdropNode?.DiscardDisplayList();
                    _drawerBackdropNode?.Dispose();
                    _drawerBackdropNode = null;
                }
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class LiquidGlassDrawable : Drawable
    {
        private readonly View _hostView;
        private readonly LiquidBackdropController _controller;
        private readonly float _density;
        private readonly float _radiusLeftDp;
        private readonly float _radiusRightDp;
        private readonly float _bottomLeftRadiusDp;
        private readonly float _bottomRightRadiusDp;
        private readonly float _blurDp;
        private readonly LiquidGlassStyle _style;
        private readonly bool _forDrawer;
        private readonly LiquidGlassDockEdges _dockEdges;
        private readonly bool _uniformContour;
        private readonly int[] _rootLoc = new int[2];
        private readonly int[] _hostLoc = new int[2];

        private RenderNode? _glassNode;
        private RuntimeShader? _shader;
        private Drawable? _fallbackDrawable;
        private Drawable? _opaqueDrawable;

        private bool _isLight;
        private bool _isPrimary;
        private bool _glassEnabled = true;
        private int _lastW = -1;
        private int _lastH = -1;
        private bool _effectDirty = true;
        private bool _shaderFailed;

        public LiquidGlassDrawable(
            View hostView,
            LiquidBackdropController controller,
            float density,
            float radiusLeftDp,
            float radiusRightDp,
            float blurDp = 18f,
            LiquidGlassStyle style = LiquidGlassStyle.Clear,
            bool forDrawer = false,
            bool isPrimary = false,
            float? bottomLeftRadiusDp = null,
            float? bottomRightRadiusDp = null,
            LiquidGlassDockEdges dockEdges = LiquidGlassDockEdges.None,
            bool uniformContour = false)
        {
            _hostView = hostView;
            _controller = controller;
            _density = density;
            _radiusLeftDp = radiusLeftDp;
            _radiusRightDp = radiusRightDp;
            _bottomLeftRadiusDp = bottomLeftRadiusDp ?? radiusLeftDp;
            _bottomRightRadiusDp = bottomRightRadiusDp ?? radiusRightDp;
            _blurDp = blurDp;
            _style = style;
            _forDrawer = forDrawer;
            _isPrimary = isPrimary;
            _dockEdges = dockEdges;
            _uniformContour = uniformContour;
            _glassEnabled = controller.IsGlassEnabled;

            _controller.Register(this);

            if (OperatingSystem.IsAndroidVersionAtLeast(33))
            {
                try
                {
                    _glassNode = new RenderNode("WaveGlassSurface");
                    _shader = new RuntimeShader(LiquidGlassShaders.LiquidGlassAgsl);
                }
                catch
                {
                    _shaderFailed = true;
                    _shader = null;
                }
            }

            RebuildFallback();
        }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
            _effectDirty = true;
            RebuildFallback();
            InvalidateSelf();
        }

        public void SetPrimary(bool isPrimary)
        {
            if (_isPrimary == isPrimary) return;
            _isPrimary = isPrimary;
            _effectDirty = true;
            RebuildFallback();
            InvalidateSelf();
        }

        public void SetGlassEnabled(bool enabled)
        {
            if (_glassEnabled == enabled) return;
            _glassEnabled = enabled;
            InvalidateSelf();
        }

        public void InvalidateHost()
        {
            if (_hostView.Visibility == ViewStates.Visible)
            {
                _hostView.Invalidate();
            }
        }

        private Drawable WrapForDockedEdges(GradientDrawable inner, int strokePx)
        {
            if (_dockEdges == LiquidGlassDockEdges.None || strokePx <= 0)
            {
                return inner;
            }

            int insetLeft = (_dockEdges & LiquidGlassDockEdges.Left) != 0 ? -strokePx : 0;
            int insetRight = (_dockEdges & LiquidGlassDockEdges.Right) != 0 ? -strokePx : 0;
            int insetBottom = (_dockEdges & LiquidGlassDockEdges.Bottom) != 0 ? -strokePx : 0;
            return new InsetDrawable(inner, insetLeft, 0, insetRight, insetBottom);
        }

        private void RebuildFallback()
        {
            float leftR = _radiusLeftDp * _density;
            float rightR = _radiusRightDp * _density;
            float botLeftR = _bottomLeftRadiusDp * _density;
            float botRightR = _bottomRightRadiusDp * _density;
            float[] radii = new[] { leftR, leftR, rightR, rightR, botRightR, botRightR, botLeftR, botLeftR };

            int strokePx = _style == LiquidGlassStyle.Player
                ? (int)Math.Max(1, 0.75f * _density)
                : (int)Math.Max(1, 1.05f * _density);

            int[] glassColors;
            Color glassStroke;

            if (_style == LiquidGlassStyle.Button)
            {
                if (_isLight)
                {
                    glassColors = _isPrimary
                        ? new[] { Color.Argb(156, 24, 34, 58).ToArgb(), Color.Argb(118, 16, 22, 40).ToArgb() }
                        : new[] { Color.Argb(132, 255, 255, 255).ToArgb(), Color.Argb(90, 232, 240, 255).ToArgb() };
                    glassStroke = Color.Argb(170, 255, 255, 255);
                }
                else
                {
                    glassColors = _isPrimary
                        ? new[] { Color.Argb(112, 255, 255, 255).ToArgb(), Color.Argb(62, 195, 218, 255).ToArgb() }
                        : new[] { Color.Argb(66, 255, 255, 255).ToArgb(), Color.Argb(34, 215, 226, 255).ToArgb() };
                    glassStroke = Color.Argb(_isPrimary ? 165 : 95, 255, 255, 255);
                }
            }
            else
            {
                glassColors = _style switch
                {
                    LiquidGlassStyle.Dense => _isLight
                        ? new[] { Color.Argb(172, 255, 255, 255).ToArgb(), Color.Argb(148, 236, 243, 255).ToArgb() }
                        : new[] { Color.Argb(156, 20, 24, 38).ToArgb(), Color.Argb(142, 11, 14, 24).ToArgb() },
                    LiquidGlassStyle.Player => _isLight
                        ? new[] { Color.Argb(108, 255, 255, 255).ToArgb(), Color.Argb(78, 234, 241, 255).ToArgb() }
                        : new[] { Color.Argb(92, 24, 29, 46).ToArgb(), Color.Argb(72, 12, 15, 25).ToArgb() },
                    _ => _isLight
                        ? new[] { Color.Argb(172, 255, 255, 255).ToArgb(), Color.Argb(142, 235, 241, 255).ToArgb() }
                        : new[] { Color.Argb(146, 28, 33, 50).ToArgb(), Color.Argb(128, 14, 17, 28).ToArgb() }
                };

                glassStroke = _style == LiquidGlassStyle.Player
                    ? (_isLight ? Color.Argb(96, 255, 255, 255) : Color.Argb(54, 255, 255, 255))
                    : (_isLight ? Color.Argb(200, 255, 255, 255) : Color.Argb(95, 255, 255, 255));
            }

            var gd = new GradientDrawable(GradientDrawable.Orientation.TopBottom, glassColors);
            gd.SetCornerRadii(radii);
            gd.SetStroke(strokePx, glassStroke);
            _fallbackDrawable?.Dispose();
            _fallbackDrawable = WrapForDockedEdges(gd, strokePx);

            int[] opaqueColors;
            Color opaqueStroke;
            if (_style == LiquidGlassStyle.Button && _isPrimary)
            {
                opaqueColors = _isLight
                    ? new[] { Color.Rgb(34, 44, 72).ToArgb(), Color.Rgb(22, 28, 48).ToArgb() }
                    : new[] { Color.Rgb(62, 76, 116).ToArgb(), Color.Rgb(46, 56, 88).ToArgb() };
                opaqueStroke = _isLight ? Color.Rgb(58, 72, 112) : Color.Rgb(104, 124, 178);
            }
            else if (_style == LiquidGlassStyle.Button)
            {
                opaqueColors = _isLight
                    ? new[] { Color.Rgb(240, 244, 252).ToArgb(), Color.Rgb(226, 233, 246).ToArgb() }
                    : new[] { Color.Rgb(34, 39, 56).ToArgb(), Color.Rgb(26, 30, 44).ToArgb() };
                opaqueStroke = _isLight ? Color.Rgb(198, 209, 228) : Color.Rgb(58, 66, 92);
            }
            else
            {
                opaqueColors = _isLight
                    ? new[] { Color.Rgb(255, 255, 255).ToArgb(), Color.Rgb(242, 246, 252).ToArgb() }
                    : new[] { Color.Rgb(28, 32, 46).ToArgb(), Color.Rgb(20, 23, 35).ToArgb() };
                opaqueStroke = _isLight ? Color.Rgb(210, 220, 236) : Color.Rgb(48, 55, 78);
            }

            var od = new GradientDrawable(GradientDrawable.Orientation.TopBottom, opaqueColors);
            od.SetCornerRadii(radii);
            od.SetStroke(strokePx, opaqueStroke);
            _opaqueDrawable?.Dispose();
            _opaqueDrawable = WrapForDockedEdges(od, strokePx);
        }

        public override void GetOutline(Outline outline)
        {
            float r = Math.Max(
                Math.Max(_radiusLeftDp, _radiusRightDp),
                Math.Max(_bottomLeftRadiusDp, _bottomRightRadiusDp)) * _density;

            if (_radiusLeftDp == 0f && _bottomLeftRadiusDp == 0f && Bounds.Width() > 0)
            {
                outline.SetRoundRect(-(int)r, Bounds.Top, Bounds.Right, Bounds.Bottom, r);
            }
            else if (_bottomLeftRadiusDp == 0f && _bottomRightRadiusDp == 0f && Bounds.Height() > 0)
            {
                outline.SetRoundRect(Bounds.Left, Bounds.Top, Bounds.Right, Bounds.Bottom + (int)r, r);
            }
            else
            {
                outline.SetRoundRect(Bounds, r);
            }
        }

        public override void Draw(Canvas canvas)
        {
            if (!_glassEnabled)
            {
                DrawDrawable(canvas, _opaqueDrawable);
                return;
            }

            if (_controller.IsCapturingBackdrop)
            {
                DrawDrawable(canvas, _fallbackDrawable);
                return;
            }

            int w = Bounds.Width();
            int h = Bounds.Height();
            if (w <= 0 || h <= 0) return;

            var backdropNode = _controller.GetBackdropNode(_forDrawer);

            if (!OperatingSystem.IsAndroidVersionAtLeast(33) ||
                _shaderFailed ||
                !canvas.IsHardwareAccelerated ||
                !_controller.HasBackdrop ||
                backdropNode == null ||
                !backdropNode.HasDisplayList ||
                _glassNode == null ||
                _shader == null)
            {
                DrawDrawable(canvas, _fallbackDrawable);
                return;
            }

            try
            {
                float blurPx = Math.Clamp(_blurDp * _density, 6f, 100f);
                int pad = (int)Math.Ceiling(blurPx * 1.25f);
                int nodeW = w + pad * 2;
                int nodeH = h + pad * 2;

                _controller.RootView.GetLocationInWindow(_rootLoc);
                _hostView.GetLocationInWindow(_hostLoc);
                float relX = _hostLoc[0] - _rootLoc[0];
                float relY = _hostLoc[1] - _rootLoc[1];

                if (_lastW != w || _lastH != h || _effectDirty)
                {
                    _lastW = w;
                    _lastH = h;
                    _effectDirty = false;

                    float leftR = _radiusLeftDp * _density;
                    float rightR = _radiusRightDp * _density;
                    float botLeftR = _bottomLeftRadiusDp * _density;
                    float botRightR = _bottomRightRadiusDp * _density;
                    float bottomExtend = (_dockEdges & LiquidGlassDockEdges.Bottom) != 0 ? 24f * _density : 0f;

                    float refHeight = _style switch
                    {
                        LiquidGlassStyle.Player => 26f,
                        LiquidGlassStyle.Dense => 22f,
                        LiquidGlassStyle.Button => 16f,
                        _ => 18f
                    };
                    float refAmount = _style switch
                    {
                        LiquidGlassStyle.Player => 24f,
                        LiquidGlassStyle.Dense => 28f,
                        LiquidGlassStyle.Button => 20f,
                        _ => 24f
                    };
                    float dispersion = _style switch
                    {
                        LiquidGlassStyle.Player => 0.24f,
                        LiquidGlassStyle.Dense => 0.26f,
                        LiquidGlassStyle.Button => 0.20f,
                        _ => 0.22f
                    };
                    float highlight = _style switch
                    {
                        LiquidGlassStyle.Player => _isLight ? 0.50f : 0.38f,
                        LiquidGlassStyle.Dense => _isLight ? 0.56f : 0.44f,
                        LiquidGlassStyle.Button => _isLight ? (_isPrimary ? 0.62f : 0.54f) : (_isPrimary ? 0.54f : 0.40f),
                        _ => _isLight ? 0.58f : 0.42f
                    };

                    float borderWidthDp = _style switch
                    {
                        LiquidGlassStyle.Player => 1.35f,
                        LiquidGlassStyle.Dense => 1.50f,
                        LiquidGlassStyle.Button => 1.50f,
                        _ => 1.70f
                    };
                    float edgeSoftnessDp = _style switch
                    {
                        LiquidGlassStyle.Player => 1.15f,
                        LiquidGlassStyle.Dense => 3.60f,
                        LiquidGlassStyle.Button => 0.90f,
                        _ => 0.85f
                    };
                    float innerGlowDp = _style switch
                    {
                        LiquidGlassStyle.Player => 11.0f,
                        LiquidGlassStyle.Dense => 6.0f,
                        LiquidGlassStyle.Button => 5.5f,
                        _ => 5.0f
                    };

                    _shader.SetFloatUniform("uBounds", pad, pad, pad + w, pad + h + bottomExtend);
                    _shader.SetFloatUniform("uRadii", leftR, rightR);
                    _shader.SetFloatUniform("uBottomRadii", botLeftR, botRightR);
                    _shader.SetFloatUniform(
                        "uDockEdges",
                        (_dockEdges & LiquidGlassDockEdges.Left) != 0 ? 1f : 0f,
                        (_dockEdges & LiquidGlassDockEdges.Right) != 0 ? 1f : 0f,
                        (_dockEdges & LiquidGlassDockEdges.Bottom) != 0 ? 1f : 0f,
                        _uniformContour ? 1f : 0f);
                    _shader.SetFloatUniform("uRefractionHeight", refHeight * _density);
                    _shader.SetFloatUniform("uRefractionAmount", refAmount * _density);
                    _shader.SetFloatUniform("uDispersion", dispersion);
                    _shader.SetFloatUniform("uVibrancy", _style == LiquidGlassStyle.Player
                        ? (_isLight ? 1.44f : 1.58f)
                        : (_isLight ? 1.42f : 1.56f));
                    _shader.SetFloatUniform("uHighlightStrength", highlight);
                    _shader.SetFloatUniform("uBorderWidth", borderWidthDp * _density);
                    _shader.SetFloatUniform("uEdgeSoftness", edgeSoftnessDp * _density);
                    _shader.SetFloatUniform("uInnerGlowWidth", innerGlowDp * _density);

                    if (_style == LiquidGlassStyle.Button)
                    {
                        if (_isLight)
                        {
                            if (_isPrimary) _shader.SetFloatUniform("uTintColor", 0.10f, 0.14f, 0.24f, 0.44f);
                            else _shader.SetFloatUniform("uTintColor", 1.00f, 1.00f, 1.00f, 0.36f);
                        }
                        else
                        {
                            if (_isPrimary) _shader.SetFloatUniform("uTintColor", 0.56f, 0.68f, 0.94f, 0.24f);
                            else _shader.SetFloatUniform("uTintColor", 0.14f, 0.17f, 0.28f, 0.26f);
                        }
                    }
                    else if (_style == LiquidGlassStyle.Dense)
                    {
                        if (_isLight) _shader.SetFloatUniform("uTintColor", 0.97f, 0.98f, 1.00f, 0.32f);
                        else _shader.SetFloatUniform("uTintColor", 0.06f, 0.08f, 0.14f, 0.26f);
                    }
                    else if (_style == LiquidGlassStyle.Player)
                    {
                        if (_isLight) _shader.SetFloatUniform("uTintColor", 1.00f, 1.00f, 1.00f, 0.18f);
                        else _shader.SetFloatUniform("uTintColor", 0.07f, 0.09f, 0.16f, 0.14f);
                    }
                    else
                    {
                        if (_isLight) _shader.SetFloatUniform("uTintColor", 1.00f, 1.00f, 1.00f, 0.34f);
                        else _shader.SetFloatUniform("uTintColor", 0.10f, 0.12f, 0.20f, 0.30f);
                    }

                    var blur = RenderEffect.CreateBlurEffect(blurPx, blurPx, Shader.TileMode.Clamp!);
                    var lens = RenderEffect.CreateRuntimeShaderEffect(_shader, "backdrop");
                    _glassNode.SetRenderEffect(RenderEffect.CreateChainEffect(lens, blur));
                }

                _glassNode.SetPosition(0, 0, nodeW, nodeH);
                bool isRecording = false;
                try
                {
                    var rc = _glassNode.BeginRecording(nodeW, nodeH);
                    isRecording = true;
                    rc.Save();
                    rc.Translate(pad - relX, pad - relY);
                    rc.DrawRenderNode(backdropNode);
                    rc.Restore();
                }
                finally
                {
                    if (isRecording)
                    {
                        try { _glassNode.EndRecording(); } catch { }
                    }
                }

                if (_glassNode.HasDisplayList)
                {
                    canvas.Save();
                    canvas.Translate(-pad, -pad);
                    canvas.DrawRenderNode(_glassNode);
                    canvas.Restore();
                }
                else
                {
                    DrawDrawable(canvas, _fallbackDrawable);
                }
            }
            catch
            {
                _shaderFailed = true;
                DrawDrawable(canvas, _fallbackDrawable);
            }
        }

        private void DrawDrawable(Canvas canvas, Drawable? drawable)
        {
            if (drawable != null)
            {
                drawable.Bounds = Bounds;
                drawable.Draw(canvas);
            }
        }

        public override void SetAlpha(int alpha) { }
        public override void SetColorFilter(ColorFilter? colorFilter) { }

#pragma warning disable CS0672, CA1422
        public override int Opacity => _glassEnabled ? (int)Format.Translucent : (int)Format.Opaque;
#pragma warning restore CS0672, CA1422

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (OperatingSystem.IsAndroidVersionAtLeast(29))
                {
                    _glassNode?.DiscardDisplayList();
                    _glassNode?.Dispose();
                    _glassNode = null;
                }
                if (OperatingSystem.IsAndroidVersionAtLeast(33))
                {
                    _shader?.Dispose();
                    _shader = null;
                }
                _fallbackDrawable?.Dispose();
                _fallbackDrawable = null;
                _opaqueDrawable?.Dispose();
                _opaqueDrawable = null;
            }
            base.Dispose(disposing);
        }
    }

    // Лёгкий Liquid Glass для карточек треков и артистов без RenderNode/RenderEffect (без циклов и просадок при скролле)
    internal sealed class LiquidTrackGlassDrawable : Drawable
    {
        private readonly View _hostView;
        private readonly LiquidBackdropController _controller;
        private readonly float _density;
        private readonly float _radiusDp;
        private readonly int[] _rootLoc = new int[2];
        private readonly int[] _hostLoc = new int[2];
        private readonly Matrix _shaderMatrix = new Matrix();
        private readonly Paint _paint = new Paint(PaintFlags.AntiAlias | PaintFlags.FilterBitmap);

        private RuntimeShader? _shader;
        private BitmapShader? _backdropShader;
        private int _lastBackdropVersion = -1;
        private int _lastW = -1;
        private int _lastH = -1;
        private bool _isLight;
        private bool _isActive;
        private bool _glassEnabled = true;
        private bool _effectDirty = true;
        private bool _shaderFailed;

        private GradientDrawable? _fallbackDrawable;
        private GradientDrawable? _opaqueDrawable;

        public LiquidTrackGlassDrawable(
            View hostView,
            LiquidBackdropController controller,
            float density,
            float radiusDp = 16f)
        {
            _hostView = hostView;
            _controller = controller;
            _density = density;
            _radiusDp = radiusDp;
            _glassEnabled = controller.IsGlassEnabled;

            if (OperatingSystem.IsAndroidVersionAtLeast(33))
            {
                try
                {
                    _shader = new RuntimeShader(LiquidGlassShaders.LiquidGlassAgsl);
                }
                catch
                {
                    _shaderFailed = true;
                    _shader = null;
                }
            }

            RebuildFallbackDrawables();
        }

        public void SetState(bool isLight, bool isActive, bool isGlassEnabled)
        {
            if (_isLight == isLight && _isActive == isActive && _glassEnabled == isGlassEnabled) return;
            _isLight = isLight;
            _isActive = isActive;
            _glassEnabled = isGlassEnabled;
            _effectDirty = true;
            RebuildFallbackDrawables();
            InvalidateSelf();
        }

        private void RebuildFallbackDrawables()
        {
            float r = _radiusDp * _density;
            int strokePx = (int)Math.Max(1, 0.75f * _density);

            int[] glassColors = _isLight
                ? (_isActive
                    ? new[] { Color.Argb(132, 255, 255, 255).ToArgb(), Color.Argb(92, 214, 232, 255).ToArgb() }
                    : new[] { Color.Argb(78, 255, 255, 255).ToArgb(), Color.Argb(44, 236, 244, 255).ToArgb() })
                : (_isActive
                    ? new[] { Color.Argb(62, 165, 202, 255).ToArgb(), Color.Argb(28, 120, 165, 235).ToArgb() }
                    : new[] { Color.Argb(26, 255, 255, 255).ToArgb(), Color.Argb(10, 255, 255, 255).ToArgb() });

            Color glassStroke = _isLight
                ? (_isActive ? Color.Argb(115, 82, 116, 198) : Color.Argb(90, 255, 255, 255))
                : (_isActive ? Color.Argb(95, 200, 224, 255) : Color.Argb(34, 255, 255, 255));

            var gd = new GradientDrawable(GradientDrawable.Orientation.TopBottom, glassColors);
            gd.SetCornerRadius(r);
            gd.SetStroke(strokePx, glassStroke);
            _fallbackDrawable?.Dispose();
            _fallbackDrawable = gd;

            int[] opaqueColors = _isLight
                ? (_isActive
                    ? new[] { Color.Rgb(234, 242, 255).ToArgb(), Color.Rgb(220, 232, 250).ToArgb() }
                    : new[] { Color.Rgb(255, 255, 255).ToArgb(), Color.Rgb(245, 248, 253).ToArgb() })
                : (_isActive
                    ? new[] { Color.Rgb(42, 49, 72).ToArgb(), Color.Rgb(32, 38, 56).ToArgb() }
                    : new[] { Color.Rgb(24, 27, 38).ToArgb(), Color.Rgb(19, 22, 32).ToArgb() });

            Color opaqueStroke = _isLight
                ? (_isActive ? Color.Rgb(120, 150, 215) : Color.Rgb(218, 226, 240))
                : (_isActive ? Color.Rgb(92, 112, 158) : Color.Rgb(40, 46, 66));

            var od = new GradientDrawable(GradientDrawable.Orientation.TopBottom, opaqueColors);
            od.SetCornerRadius(r);
            od.SetStroke(strokePx, opaqueStroke);
            _opaqueDrawable?.Dispose();
            _opaqueDrawable = od;
        }

        public override void Draw(Canvas canvas)
        {
            if (!_glassEnabled)
            {
                DrawDrawable(canvas, _opaqueDrawable);
                return;
            }

            int w = Bounds.Width();
            int h = Bounds.Height();
            if (w <= 0 || h <= 0) return;

            var bmp = _controller.GetBackdropBitmap(out int bmpVersion);
            int rootW = _controller.RootView.Width;
            int rootH = _controller.RootView.Height;

            if (!OperatingSystem.IsAndroidVersionAtLeast(33) ||
                _shaderFailed ||
                !canvas.IsHardwareAccelerated ||
                _shader == null ||
                bmp == null ||
                rootW <= 0 ||
                rootH <= 0)
            {
                DrawDrawable(canvas, _fallbackDrawable);
                return;
            }

            try
            {
                if (_backdropShader == null || _lastBackdropVersion != bmpVersion)
                {
                    _backdropShader?.Dispose();
                    _backdropShader = new BitmapShader(bmp, Shader.TileMode.Clamp!, Shader.TileMode.Clamp!);
                    _lastBackdropVersion = bmpVersion;
                }

                _controller.RootView.GetLocationInWindow(_rootLoc);
                _hostView.GetLocationInWindow(_hostLoc);
                float relX = _hostLoc[0] - _rootLoc[0];
                float relY = _hostLoc[1] - _rootLoc[1];

                _shaderMatrix.Reset();
                _shaderMatrix.SetScale((float)rootW / bmp.Width, (float)rootH / bmp.Height);
                _shaderMatrix.PostTranslate(-relX, -relY);
                _backdropShader.SetLocalMatrix(_shaderMatrix);
                _shader.SetInputShader("backdrop", _backdropShader);

                if (_lastW != w || _lastH != h || _effectDirty)
                {
                    _lastW = w;
                    _lastH = h;
                    _effectDirty = false;

                    float r = _radiusDp * _density;
                    float highlight = _isLight
                        ? (_isActive ? 0.64f : 0.46f)
                        : (_isActive ? 0.54f : 0.36f);

                    _shader.SetFloatUniform("uBounds", 0f, 0f, w, h);
                    _shader.SetFloatUniform("uRadii", r, r);
                    _shader.SetFloatUniform("uBottomRadii", r, r);
                    _shader.SetFloatUniform("uDockEdges", 0f, 0f, 0f, 0f);
                    _shader.SetFloatUniform("uRefractionHeight", 18f * _density);
                    _shader.SetFloatUniform("uRefractionAmount", 24f * _density);
                    _shader.SetFloatUniform("uDispersion", 0.28f);
                    _shader.SetFloatUniform("uVibrancy", _isLight ? 1.46f : 1.72f);
                    _shader.SetFloatUniform("uHighlightStrength", highlight);
                    _shader.SetFloatUniform("uBorderWidth", 1.3f * _density);
                    _shader.SetFloatUniform("uEdgeSoftness", 2.0f * _density);
                    _shader.SetFloatUniform("uInnerGlowWidth", 10.0f * _density);

                    if (_isLight)
                    {
                        if (_isActive) _shader.SetFloatUniform("uTintColor", 0.86f, 0.92f, 1.00f, 0.46f);
                        else _shader.SetFloatUniform("uTintColor", 1.00f, 1.00f, 1.00f, 0.32f);
                    }
                    else
                    {
                        if (_isActive) _shader.SetFloatUniform("uTintColor", 0.16f, 0.24f, 0.42f, 0.34f);
                        else _shader.SetFloatUniform("uTintColor", 0.08f, 0.10f, 0.18f, 0.24f);
                    }
                }

                _paint.SetShader(_shader);
                canvas.DrawRect(0f, 0f, w, h, _paint);
            }
            catch
            {
                _shaderFailed = true;
                DrawDrawable(canvas, _fallbackDrawable);
            }
        }

        private void DrawDrawable(Canvas canvas, Drawable? drawable)
        {
            if (drawable != null)
            {
                drawable.Bounds = Bounds;
                drawable.Draw(canvas);
            }
        }

        public override void SetAlpha(int alpha) { }
        public override void SetColorFilter(ColorFilter? colorFilter) { }

#pragma warning disable CS0672, CA1422
        public override int Opacity => _glassEnabled ? (int)Format.Translucent : (int)Format.Opaque;
#pragma warning restore CS0672, CA1422

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _paint.SetShader(null);
                _paint.Dispose();
                if (OperatingSystem.IsAndroidVersionAtLeast(33))
                {
                    _shader?.Dispose();
                    _shader = null;
                }
                _backdropShader?.Dispose();
                _backdropShader = null;
                _fallbackDrawable?.Dispose();
                _fallbackDrawable = null;
                _opaqueDrawable?.Dispose();
                _opaqueDrawable = null;
            }
            base.Dispose(disposing);
        }
    }
}