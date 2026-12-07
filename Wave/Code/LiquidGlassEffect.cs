using Android.Views;
using Android.Graphics;
using Android.Graphics.Drawables;

namespace Wave.Code
{
    internal enum LiquidGlassStyle
    {
        Clear = 0,
        Player = 1,
        Dense = 2
    }

    internal sealed class LiquidBackdropController : Java.Lang.Object, ViewTreeObserver.IOnPreDrawListener
    {
        private readonly View _rootView;
        private readonly View _backdropView;
        private readonly View _tabPlayer;
        private readonly View _listTracks;
        private readonly View _tabSettings;
        private readonly View _mainContent;
        private readonly View _drawerOverlay;
        private readonly List<LiquidGlassDrawable> _targets = new();
        private readonly int[] _rootLoc = new int[2];
        private readonly int[] _childLoc = new int[2];

        private RenderNode? _backdropNode;
        private RenderNode? _drawerBackdropNode;
        private int _lastW;
        private int _lastH;
        private bool _isAttached;
        private bool _isCapturingBackdrop;
        private bool _isCapturingDrawer;

        public LiquidBackdropController(
            View rootView,
            View backdropView,
            View tabPlayer,
            View listTracks,
            View tabSettings,
            View mainContent,
            View drawerOverlay)
        {
            _rootView = rootView;
            _backdropView = backdropView;
            _tabPlayer = tabPlayer;
            _listTracks = listTracks;
            _tabSettings = tabSettings;
            _mainContent = mainContent;
            _drawerOverlay = drawerOverlay;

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
        public bool IsCapturingDrawer => _isCapturingDrawer;
        public bool HasBackdrop =>
            OperatingSystem.IsAndroidVersionAtLeast(33) && _backdropNode != null && _lastW > 0 && _lastH > 0;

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
        }

        public RenderNode? GetBackdropNode(bool forDrawer)
        {
            return forDrawer ? _drawerBackdropNode : _backdropNode;
        }

        public bool OnPreDraw()
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(33) || _isCapturingBackdrop || _isCapturingDrawer)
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
            try
            {
                _backdropNode.SetPosition(0, 0, w, h);
                var rc = _backdropNode.BeginRecording(w, h);
                DrawViewAtOffset(rc, _backdropView);
                if (_tabPlayer.Visibility == ViewStates.Visible)
                {
                    DrawViewAtOffset(rc, _listTracks);
                }
                else if (_tabSettings.Visibility == ViewStates.Visible)
                {
                    DrawViewAtOffset(rc, _tabSettings);
                }
                _backdropNode.EndRecording();
            }
            catch { }
            finally
            {
                _isCapturingBackdrop = false;
            }

            if (_drawerOverlay.Visibility == ViewStates.Visible && _drawerBackdropNode != null)
            {
                _isCapturingDrawer = true;
                try
                {
                    _drawerBackdropNode.SetPosition(0, 0, w, h);
                    var drc = _drawerBackdropNode.BeginRecording(w, h);
                    DrawViewAtOffset(drc, _backdropView);
                    DrawViewAtOffset(drc, _mainContent);
                    _drawerBackdropNode.EndRecording();
                }
                catch { }
                finally
                {
                    _isCapturingDrawer = false;
                }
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
        private const string LiquidGlassAgsl = @"
uniform shader backdrop;
uniform float4 uBounds;
uniform float2 uRadii;
uniform float uRefractionHeight;
uniform float uRefractionAmount;
uniform float uDispersion;
uniform float uVibrancy;
uniform float4 uTintColor;
uniform float uHighlightStrength;
uniform float uBorderWidth;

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

    float radius = clamp((p.x < 0.0) ? uRadii.x : uRadii.y, 0.0, min(halfSize.x, halfSize.y));
    float sd = sdRoundedRect(p, halfSize, radius);
    if (sd > 1.0) {
        return half4(0.0);
    }

    float depth = max(-sd, 0.0);
    float2 normal = sdNormal(p, halfSize, radius);

    float t = clamp(1.0 - depth / max(uRefractionHeight, 1.0), 0.0, 1.0);
    float lensCurve = pow(max(t, 0.0001), 1.75);
    float2 offset = normal * (lensCurve * uRefractionAmount);

    float3 refracted = float3(
        float(backdrop.eval(coord - offset * (1.0 + uDispersion)).r),
        float(backdrop.eval(coord - offset).g),
        float(backdrop.eval(coord - offset * (1.0 - uDispersion)).b)
    );

    float lum = dot(refracted, float3(0.2126, 0.7152, 0.0722));
    float3 vibrant = mix(float3(lum), refracted, uVibrancy);
    float3 glass = mix(vibrant, uTintColor.rgb, uTintColor.a);

    float rimMask = smoothstep(uBorderWidth, 0.0, depth);
    float dirLight = pow(max(abs(dot(normal, normalize(float2(-0.62, -0.78)))), 0.0001), 1.6);
    float specular = rimMask * (0.24 + 0.76 * dirLight) * uHighlightStrength;
    glass = clamp(glass + float3(specular), 0.0, 1.0);

    float aa = clamp(0.5 - sd, 0.0, 1.0);
    return half4(glass * aa, aa);
}";

        private readonly View _hostView;
        private readonly LiquidBackdropController _controller;
        private readonly float _density;
        private readonly float _radiusLeftDp;
        private readonly float _radiusRightDp;
        private readonly float _blurDp;
        private readonly LiquidGlassStyle _style;
        private readonly bool _forDrawer;
        private readonly int[] _rootLoc = new int[2];
        private readonly int[] _hostLoc = new int[2];

        private RenderNode? _glassNode;
        private RuntimeShader? _shader;
        private GradientDrawable? _fallbackDrawable;

        private bool _isLight;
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
            bool forDrawer = false)
        {
            _hostView = hostView;
            _controller = controller;
            _density = density;
            _radiusLeftDp = radiusLeftDp;
            _radiusRightDp = radiusRightDp;
            _blurDp = blurDp;
            _style = style;
            _forDrawer = forDrawer;

            _controller.Register(this);

            if (OperatingSystem.IsAndroidVersionAtLeast(33))
            {
                try
                {
                    _glassNode = new RenderNode("WaveGlassSurface");
                    _shader = new RuntimeShader(LiquidGlassAgsl);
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

        public void InvalidateHost()
        {
            if (_hostView.Visibility == ViewStates.Visible)
            {
                _hostView.Invalidate();
            }
        }

        private void RebuildFallback()
        {
            float leftR = _radiusLeftDp * _density;
            float rightR = _radiusRightDp * _density;
            int strokePx = (int)Math.Max(1, 1.1f * _density);

            int[] colors = _style switch
            {
                LiquidGlassStyle.Dense => _isLight
                    ? new[] { Color.Argb(172, 255, 255, 255).ToArgb(), Color.Argb(148, 236, 243, 255).ToArgb() }
                    : new[] { Color.Argb(156, 20, 24, 38).ToArgb(), Color.Argb(142, 11, 14, 24).ToArgb() },
                LiquidGlassStyle.Player => _isLight
                    ? new[] { Color.Argb(118, 255, 255, 255).ToArgb(), Color.Argb(90, 235, 241, 255).ToArgb() }
                    : new[] { Color.Argb(104, 24, 28, 44).ToArgb(), Color.Argb(86, 12, 15, 24).ToArgb() },
                _ => _isLight
                    ? new[] { Color.Argb(172, 255, 255, 255).ToArgb(), Color.Argb(142, 235, 241, 255).ToArgb() }
                    : new[] { Color.Argb(146, 28, 33, 50).ToArgb(), Color.Argb(128, 14, 17, 28).ToArgb() }
            };

            var gd = new GradientDrawable(GradientDrawable.Orientation.TopBottom, colors);
            gd.SetCornerRadii(new[] { leftR, leftR, rightR, rightR, rightR, rightR, leftR, leftR });
            gd.SetStroke(
                strokePx,
                _isLight ? Color.Argb(220, 255, 255, 255) : Color.Argb(115, 255, 255, 255));
            _fallbackDrawable = gd;
        }

        public override void GetOutline(Outline outline)
        {
            float r = Math.Max(_radiusLeftDp, _radiusRightDp) * _density;
            if (_radiusLeftDp == 0f && Bounds.Width() > 0)
            {
                outline.SetRoundRect(-(int)r, Bounds.Top, Bounds.Right, Bounds.Bottom, r);
            }
            else
            {
                outline.SetRoundRect(Bounds, r);
            }
        }

        public override void Draw(Canvas canvas)
        {
            if ((!_forDrawer && _controller.IsCapturingBackdrop) ||
                (_forDrawer && _controller.IsCapturingDrawer))
            {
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
                _glassNode == null ||
                _shader == null)
            {
                DrawFallback(canvas);
                return;
            }

            try
            {
                float blurPx = Math.Clamp(_blurDp * _density, 6f, 68f);
                int pad = (int)Math.Ceiling(blurPx * 1.15f);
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

                    float refHeight = _style == LiquidGlassStyle.Player ? 26f : (_style == LiquidGlassStyle.Dense ? 24f : 18f);
                    float refAmount = _style == LiquidGlassStyle.Player ? 36f : (_style == LiquidGlassStyle.Dense ? 34f : 24f);
                    float dispersion = _style == LiquidGlassStyle.Player ? 0.30f : (_style == LiquidGlassStyle.Dense ? 0.28f : 0.22f);
                    float highlight = _style == LiquidGlassStyle.Player
                        ? (_isLight ? 0.72f : 0.58f)
                        : (_style == LiquidGlassStyle.Dense
                            ? (_isLight ? 0.70f : 0.56f)
                            : (_isLight ? 0.62f : 0.44f));

                    _shader.SetFloatUniform("uBounds", pad, pad, pad + w, pad + h);
                    _shader.SetFloatUniform("uRadii", leftR, rightR);
                    _shader.SetFloatUniform("uRefractionHeight", refHeight * _density);
                    _shader.SetFloatUniform("uRefractionAmount", refAmount * _density);
                    _shader.SetFloatUniform("uDispersion", dispersion);
                    _shader.SetFloatUniform("uVibrancy", _isLight ? 1.42f : 1.56f);
                    _shader.SetFloatUniform("uHighlightStrength", highlight);
                    _shader.SetFloatUniform("uBorderWidth", 2.0f * _density);

                    if (_style == LiquidGlassStyle.Dense)
                    {
                        if (_isLight) _shader.SetFloatUniform("uTintColor", 0.97f, 0.98f, 1.00f, 0.32f);
                        else _shader.SetFloatUniform("uTintColor", 0.06f, 0.08f, 0.14f, 0.26f);
                    }
                    else if (_style == LiquidGlassStyle.Player)
                    {
                        if (_isLight) _shader.SetFloatUniform("uTintColor", 1.00f, 1.00f, 1.00f, 0.22f);
                        else _shader.SetFloatUniform("uTintColor", 0.07f, 0.09f, 0.16f, 0.15f);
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
                var rc = _glassNode.BeginRecording(nodeW, nodeH);
                rc.Save();
                rc.Translate(pad - relX, pad - relY);
                rc.DrawRenderNode(backdropNode);
                rc.Restore();
                _glassNode.EndRecording();

                canvas.Save();
                canvas.Translate(-pad, -pad);
                canvas.DrawRenderNode(_glassNode);
                canvas.Restore();
            }
            catch
            {
                _shaderFailed = true;
                DrawFallback(canvas);
            }
        }

        private void DrawFallback(Canvas canvas)
        {
            if (_fallbackDrawable != null)
            {
                _fallbackDrawable.Bounds = Bounds;
                _fallbackDrawable.Draw(canvas);
            }
        }

        public override void SetAlpha(int alpha) { }
        public override void SetColorFilter(ColorFilter? colorFilter) { }

#pragma warning disable CS0672, CA1422
        public override int Opacity => (int)Format.Translucent;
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
            }
            base.Dispose(disposing);
        }
    }
}