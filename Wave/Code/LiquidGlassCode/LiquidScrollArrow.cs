using Android.OS;
using Android.Views;
using Android.Content;
using Android.Graphics;

namespace Wave.Code
{
    internal enum ScrollArrowDirection
    {
        Up = 0,
        Down = 1
    }

    internal sealed class LiquidScrollArrowView : View
    {
        private readonly ScrollArrowDirection _direction;
        private readonly float _density;
        private readonly Paint _glowPaint = new Paint(PaintFlags.AntiAlias);
        private readonly Paint _chevronPaint = new Paint(PaintFlags.AntiAlias);
        private readonly Android.Graphics.Path _chevronPath = new Android.Graphics.Path();
        private readonly Java.Lang.Runnable _tickRunnable;

        private bool _isAttached;
        private bool _tickScheduled;
        private Color _baseColor = Color.Rgb(255, 255, 255);
        private float _impulseBoost;
        private long _impulseUntilMs;

        public LiquidScrollArrowView(Context context, ScrollArrowDirection direction, float density) : base(context)
        {
            _direction = direction;
            _density = density;
            _tickRunnable = new Java.Lang.Runnable(OnTick);

            _chevronPaint.SetStyle(Paint.Style.Stroke);
            _chevronPaint.StrokeCap = Paint.Cap.Round;
            _chevronPaint.StrokeJoin = Paint.Join.Round;
            _chevronPaint.StrokeWidth = 2.3f * _density;

            _glowPaint.SetStyle(Paint.Style.Stroke);
            _glowPaint.StrokeCap = Paint.Cap.Round;
            _glowPaint.StrokeJoin = Paint.Join.Round;
            _glowPaint.StrokeWidth = 5.4f * _density;

            Clickable = true;
            Focusable = true;
        }

        public void SetTheme(bool isLight)
        {
            _baseColor = isLight ? Color.Rgb(22, 28, 44) : Color.Rgb(248, 250, 255);
            Invalidate();
        }

        public void TriggerImpulse()
        {
            _impulseBoost = 1f;
            _impulseUntilMs = SystemClock.UptimeMillis() + 340L;
            if (_isAttached && IsShown)
            {
                ScheduleNextTick();
                Invalidate();
            }
        }

        private void ScheduleNextTick()
        {
            if (_tickScheduled || !_isAttached || !IsShown) return;
            _tickScheduled = true;
            PostDelayed(_tickRunnable, 22);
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
            if (!_isAttached || !IsShown) return;

            long now = SystemClock.UptimeMillis();
            if (_impulseUntilMs > now)
            {
                _impulseBoost = (_impulseUntilMs - now) / 340f;
            }
            else
            {
                _impulseBoost = 0f;
            }

            Invalidate();
            ScheduleNextTick();
        }

        protected override void OnAttachedToWindow()
        {
            base.OnAttachedToWindow();
            _isAttached = true;
            if (IsShown)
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
            if (_isAttached && IsShown)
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

            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float sign = _direction == ScrollArrowDirection.Up ? -1f : 1f;
            float phase = (SystemClock.UptimeMillis() % 1350L) / 1350f;
            float wave = 0.5f - 0.5f * MathF.Cos(phase * MathF.Tau);

            float halfSpan = 6.2f * _density;
            float tipOffset = 4.6f * _density;
            float stackGap = 5.4f * _density;
            float shift = sign * ((wave - 0.5f) * 2.4f * _density + _impulseBoost * 3.0f * _density);

            // Ведущая стрелка
            float leadY = cy + sign * (stackGap * 0.45f) + shift;
            float leadAlpha = 0.52f + 0.48f * wave;
            DrawChevron(canvas, cx, leadY, halfSpan, tipOffset, sign, leadAlpha);

            // Вторая (догоняющая) стрелка для эффекта потока
            float trailPhase = (phase + 0.45f) % 1f;
            float trailWave = 0.5f - 0.5f * MathF.Cos(trailPhase * MathF.Tau);
            float trailY = cy - sign * (stackGap * 0.65f) + sign * ((trailWave - 0.5f) * 2.4f * _density + _impulseBoost * 2.0f * _density);
            float trailAlpha = 0.28f + 0.44f * trailWave;
            DrawChevron(canvas, cx, trailY, halfSpan * 0.86f, tipOffset * 0.86f, sign, trailAlpha);
        }

        private void DrawChevron(Canvas canvas, float cx, float baseY, float halfSpan, float tipOffset, float sign, float alphaFactor)
        {
            _chevronPath.Reset();
            float wingY = baseY - sign * tipOffset * 0.55f;
            float tipY = baseY + sign * tipOffset * 0.55f;

            _chevronPath.MoveTo(cx - halfSpan, wingY);
            _chevronPath.LineTo(cx, tipY);
            _chevronPath.LineTo(cx + halfSpan, wingY);

            int aMain = Math.Clamp((int)(245 * alphaFactor), 40, 255);
            int aGlow = Math.Clamp((int)(62 * alphaFactor), 8, 96);

            _glowPaint.Color = Color.Argb(aGlow, _baseColor.R, _baseColor.G, _baseColor.B);
            canvas.DrawPath(_chevronPath, _glowPaint);

            _chevronPaint.Color = Color.Argb(aMain, _baseColor.R, _baseColor.G, _baseColor.B);
            canvas.DrawPath(_chevronPath, _chevronPaint);
        }
    }
}