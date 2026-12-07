using Android.OS;
using Android.Views;
using Android.Content;
using Android.Graphics;

namespace Wave.Code
{
    // Экономичная мини-волна (работает ~30 FPS только пока активный трек играет и виден на экране)
    internal sealed class MiniSoundWaveView : View
    {
        private readonly Paint _barPaint = new Paint(PaintFlags.AntiAlias);
        private readonly RectF _barRect = new RectF();
        private readonly Java.Lang.Runnable _tickRunnable;
        private readonly float _density;

        private bool _isAnimating;
        private bool _isAttached;
        private bool _tickScheduled;

        public MiniSoundWaveView(Context context, float density) : base(context)
        {
            _density = density;
            _tickRunnable = new Java.Lang.Runnable(OnTick);
        }

        public void SetBarColor(Color color)
        {
            if (_barPaint.Color.ToArgb() == color.ToArgb()) return;
            _barPaint.Color = color;
            Invalidate();
        }

        public void SetAnimating(bool animate)
        {
            if (_isAnimating == animate) return;
            _isAnimating = animate;
            if (_isAnimating && _isAttached && IsShown)
            {
                ScheduleNextTick();
            }
            else
            {
                CancelTick();
                Invalidate();
            }
        }

        private void ScheduleNextTick()
        {
            if (_tickScheduled || !_isAnimating || !_isAttached || !IsShown) return;
            _tickScheduled = true;
            PostDelayed(_tickRunnable, 34);
        }

        private void CancelTick()
        {
            if (!_tickScheduled) return;
            _tickScheduled = false;
            RemoveCallbacks(_tickRunnable);
        }

        private void OnTick()
        {
            _tickScheduled = false;
            if (!_isAnimating || !_isAttached || !IsShown) return;
            Invalidate();
            ScheduleNextTick();
        }

        protected override void OnAttachedToWindow()
        {
            base.OnAttachedToWindow();
            _isAttached = true;
            if (_isAnimating && IsShown)
            {
                ScheduleNextTick();
            }
        }

        protected override void OnDetachedFromWindow()
        {
            _isAttached = false;
            CancelTick();
            base.OnDetachedFromWindow();
        }

        protected override void OnVisibilityChanged(View changedView, ViewStates visibility)
        {
            base.OnVisibilityChanged(changedView, visibility);
            if (_isAnimating && _isAttached && IsShown)
            {
                ScheduleNextTick();
            }
            else
            {
                CancelTick();
            }
        }

        protected override void OnDraw(Canvas canvas)
        {
            int w = Width;
            int h = Height;
            if (w <= 0 || h <= 0) return;

            float barW = 2.6f * _density;
            float gap = 2.2f * _density;
            float totalW = barW * 3f + gap * 2f;
            float startX = (w - totalW) * 0.5f;
            float radius = barW * 0.5f;
            float minH = Math.Max(barW, h * 0.24f);
            float maxH = h * 0.90f;

            float f0, f1, f2;
            if (_isAnimating)
            {
                float t = (SystemClock.UptimeMillis() % 60_000L) * 0.001f;
                f0 = 0.5f + 0.5f * MathF.Sin(t * 5.4f);
                f1 = 0.5f + 0.5f * MathF.Sin(t * 6.8f + 1.9f);
                f2 = 0.5f + 0.5f * MathF.Sin(t * 4.7f + 3.6f);
            }
            else
            {
                f0 = 0.25f;
                f1 = 0.72f;
                f2 = 0.42f;
            }

            DrawBar(canvas, startX, minH + (maxH - minH) * f0, barW, h, radius);
            DrawBar(canvas, startX + barW + gap, minH + (maxH - minH) * f1, barW, h, radius);
            DrawBar(canvas, startX + (barW + gap) * 2f, minH + (maxH - minH) * f2, barW, h, radius);
        }

        private void DrawBar(Canvas canvas, float x, float barH, float barW, int viewH, float radius)
        {
            float top = (viewH - barH) * 0.5f;
            _barRect.Set(x, top, x + barW, top + barH);
            canvas.DrawRoundRect(_barRect, radius, radius, _barPaint);
        }
    }
}
