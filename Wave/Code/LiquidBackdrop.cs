using Android.Views;
using Android.Content;
using Android.Graphics;

namespace Wave.Code
{
    // Статичный кэшированный стеклянный фон (0 FPS в простое, без real-time blur-шейдера)
    internal sealed class LiquidBackdropView : View
    {
        private readonly Paint _orbPaint = new Paint(PaintFlags.AntiAlias);
        private readonly Paint _blitPaint = new Paint(PaintFlags.FilterBitmap | PaintFlags.Dither);
        private readonly Rect _dstRect = new Rect();
        private Bitmap? _cachedBitmap;
        private int _w;
        private int _h;
        private bool _isLight;

        public LiquidBackdropView(Context context) : base(context) { }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
            RebuildBackdropBitmap();
            Invalidate();
        }

        protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
        {
            base.OnSizeChanged(w, h, oldw, oldh);
            if (_w == w && _h == h) return;
            _w = w;
            _h = h;
            _dstRect.Set(0, 0, w, h);
            RebuildBackdropBitmap();
        }

        private void RebuildBackdropBitmap()
        {
            if (_w <= 0 || _h <= 0) return;

            RecycleBitmap();

            int bw = 192;
            int bh = Math.Clamp((int)(192f * _h / Math.Max(_w, 1)), 128, 384);
            _cachedBitmap = Bitmap.CreateBitmap(bw, bh, Bitmap.Config.Argb8888!);
            if (_cachedBitmap == null) return;

            using var c = new Canvas(_cachedBitmap);
            c.DrawColor(_isLight ? Color.Rgb(234, 240, 250) : Color.Rgb(4, 5, 10));

            float maxDim = Math.Max(bw, bh);
            float r1 = maxDim * 0.48f;
            float r2 = maxDim * 0.54f;
            float r3 = maxDim * 0.46f;

            RadialGradient orb1, orb2, orb3;
            if (_isLight)
            {
                orb1 = new RadialGradient(0f, 0f, r1,
                    new int[] { Color.Argb(145, 120, 172, 255), Color.Argb(50, 160, 198, 255), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f }, Shader.TileMode.Clamp!);
                orb2 = new RadialGradient(0f, 0f, r2,
                    new int[] { Color.Argb(130, 175, 155, 255), Color.Argb(45, 200, 185, 255), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f }, Shader.TileMode.Clamp!);
                orb3 = new RadialGradient(0f, 0f, r3,
                    new int[] { Color.Argb(125, 118, 214, 232), Color.Argb(40, 165, 230, 240), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f }, Shader.TileMode.Clamp!);
            }
            else
            {
                orb1 = new RadialGradient(0f, 0f, r1,
                    new int[] { Color.Argb(92, 84, 128, 240), Color.Argb(24, 58, 92, 195), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f }, Shader.TileMode.Clamp!);
                orb2 = new RadialGradient(0f, 0f, r2,
                    new int[] { Color.Argb(80, 124, 108, 218), Color.Argb(20, 84, 74, 168), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f }, Shader.TileMode.Clamp!);
                orb3 = new RadialGradient(0f, 0f, r3,
                    new int[] { Color.Argb(70, 58, 168, 198), Color.Argb(18, 46, 132, 170), Color.Transparent },
                    new float[] { 0f, 0.55f, 1f }, Shader.TileMode.Clamp!);
            }

            DrawOrb(c, orb1, bw * 0.24f, bh * 0.16f, r1);
            DrawOrb(c, orb2, bw * 0.78f, bh * 0.48f, r2);
            DrawOrb(c, orb3, bw * 0.34f, bh * 0.84f, r3);

            orb1.Dispose();
            orb2.Dispose();
            orb3.Dispose();
        }

        private void DrawOrb(Canvas c, RadialGradient grad, float cx, float cy, float radius)
        {
            c.Save();
            c.Translate(cx, cy);
            _orbPaint.SetShader(grad);
            c.DrawCircle(0f, 0f, radius, _orbPaint);
            c.Restore();
        }

        protected override void OnDraw(Canvas canvas)
        {
            if (_cachedBitmap != null && !_cachedBitmap.IsRecycled)
            {
                canvas.DrawBitmap(_cachedBitmap, null, _dstRect, _blitPaint);
            }
            else
            {
                canvas.DrawColor(_isLight ? Color.Rgb(234, 240, 250) : Color.Rgb(4, 5, 10));
            }
        }

        private void RecycleBitmap()
        {
            if (_cachedBitmap != null)
            {
                if (!_cachedBitmap.IsRecycled) _cachedBitmap.Recycle();
                _cachedBitmap.Dispose();
                _cachedBitmap = null;
            }
        }

        protected override void OnDetachedFromWindow()
        {
            RecycleBitmap();
            base.OnDetachedFromWindow();
        }
    }
}
