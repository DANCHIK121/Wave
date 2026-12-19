using System;

using Android.OS;
using Android.Views;
using Android.Content;
using Android.Graphics;

namespace Wave.Code
{
    internal sealed class LiquidHeartButtonView : View
    {
        private readonly float _density;
        private readonly Paint _glowPaint = new Paint(PaintFlags.AntiAlias);
        private readonly Paint _strokePaint = new Paint(PaintFlags.AntiAlias);
        private readonly Paint _fillPaint = new Paint(PaintFlags.AntiAlias);
        private readonly Paint _ringPaint = new Paint(PaintFlags.AntiAlias);
        private readonly Paint _sparkPaint = new Paint(PaintFlags.AntiAlias);
        private readonly Android.Graphics.Path _heartPath = new Android.Graphics.Path();
        private readonly Java.Lang.Runnable _tickRunnable;

        private bool _isAttached;
        private bool _tickScheduled;
        private bool _isLight;
        private bool _isLiked;
        private bool _isBusy;

        private Color _outlineColor = Color.Rgb(248, 250, 255);
        private Color _likedColor = Color.Rgb(255, 72, 118);
        private Color _likedGlowColor = Color.Rgb(255, 116, 152);

        private long _impulseStartMs;
        private long _impulseUntilMs;
        private float _impulseProgress = 1f;
        private bool _impulseWasLike;

        private const long BurstDurationMs = 520L;

        public LiquidHeartButtonView(Context context, float density) : base(context)
        {
            _density = density;
            _tickRunnable = new Java.Lang.Runnable(OnTick);

            _strokePaint.SetStyle(Paint.Style.Stroke);
            _strokePaint.StrokeCap = Paint.Cap.Round;
            _strokePaint.StrokeJoin = Paint.Join.Round;
            _strokePaint.StrokeWidth = 2.15f * _density;

            _glowPaint.SetStyle(Paint.Style.Stroke);
            _glowPaint.StrokeCap = Paint.Cap.Round;
            _glowPaint.StrokeJoin = Paint.Join.Round;
            _glowPaint.StrokeWidth = 5.2f * _density;

            _fillPaint.SetStyle(Paint.Style.Fill);

            _ringPaint.SetStyle(Paint.Style.Stroke);
            _ringPaint.StrokeWidth = 1.7f * _density;

            _sparkPaint.SetStyle(Paint.Style.Fill);

            Clickable = true;
            Focusable = true;
            ContentDescription = "Нравится";
        }

        public bool IsLiked => _isLiked;

        public void SetTheme(bool isLight)
        {
            _isLight = isLight;
            _outlineColor = isLight ? Color.Rgb(28, 34, 52) : Color.Rgb(248, 250, 255);
            _likedColor = isLight ? Color.Rgb(228, 44, 92) : Color.Rgb(255, 74, 120);
            _likedGlowColor = isLight ? Color.Rgb(255, 102, 142) : Color.Rgb(255, 128, 162);
            Invalidate();
        }

        public void SetLiked(bool liked, bool animate = true)
        {
            bool changed = _isLiked != liked;
            _isLiked = liked;
            if (changed && animate)
            {
                TriggerImpulse(liked);
            }
            else
            {
                Invalidate();
            }
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            Alpha = busy ? 0.65f : 1f;
            Invalidate();
        }

        public void TriggerImpulse(bool asLike)
        {
            long now = SystemClock.UptimeMillis();
            _impulseStartMs = now;
            _impulseUntilMs = now + BurstDurationMs;
            _impulseProgress = 0f;
            _impulseWasLike = asLike;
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
                _impulseProgress = Math.Clamp((now - _impulseStartMs) / (float)BurstDurationMs, 0f, 1f);
            }
            else
            {
                _impulseProgress = 1f;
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
            long now = SystemClock.UptimeMillis();

            float basePhase = (now % 1600L) / 1600f;
            float breath = 0.5f - 0.5f * MathF.Cos(basePhase * MathF.Tau);

            float scale = 1f;
            if (_isLiked)
            {
                scale += breath * 0.055f;
            }

            // Пружинистый импульс при нажатии
            if (_impulseProgress < 1f)
            {
                float t = _impulseProgress;
                if (_impulseWasLike)
                {
                    float pop = MathF.Sin(t * MathF.PI * 1.65f) * (1f - t) * 0.34f;
                    scale += pop;
                }
                else
                {
                    float dip = MathF.Sin(t * MathF.PI) * (1f - t) * 0.16f;
                    scale -= dip;
                }

                // Волна-кольцо и брызги только при постановке лайка
                if (_impulseWasLike)
                {
                    float ringRadius = (8.5f + 13.5f * t) * _density;
                    int ringAlpha = Math.Clamp((int)((1f - t) * 165f), 0, 180);
                    _ringPaint.Color = Color.Argb(ringAlpha, _likedGlowColor.R, _likedGlowColor.G, _likedGlowColor.B);
                    canvas.DrawCircle(cx, cy, ringRadius, _ringPaint);

                    int sparkCount = 6;
                    for (int i = 0; i < sparkCount; i++)
                    {
                        float angle = (MathF.Tau / sparkCount) * i - MathF.PI * 0.5f;
                        float dist = (10.5f + 10.5f * (1f - (1f - t) * (1f - t))) * _density;
                        float sx = cx + MathF.Cos(angle) * dist;
                        float sy = cy + MathF.Sin(angle) * dist;
                        float sr = (1f - t) * 2.15f * _density;
                        int sa = Math.Clamp((int)((1f - t) * 235f), 0, 240);
                        _sparkPaint.Color = Color.Argb(sa, _likedGlowColor.R, _likedGlowColor.G, _likedGlowColor.B);
                        canvas.DrawCircle(sx, sy, Math.Max(0.4f, sr), _sparkPaint);
                    }
                }
            }

            float radius = Math.Min(w, h) * 0.25f * scale;
            BuildHeartPath(cx, cy + 0.8f * _density, radius);

            if (_isLiked)
            {
                int glowAlpha = Math.Clamp((int)((0.34f + 0.22f * breath) * 255f), 40, 165);
                _glowPaint.Color = Color.Argb(glowAlpha, _likedGlowColor.R, _likedGlowColor.G, _likedGlowColor.B);
                canvas.DrawPath(_heartPath, _glowPaint);

                _fillPaint.Color = _likedColor;
                canvas.DrawPath(_heartPath, _fillPaint);

                _strokePaint.Color = Color.Argb(
                    235,
                    Math.Min(255, _likedGlowColor.R + 20),
                    Math.Min(255, _likedGlowColor.G + 20),
                    Math.Min(255, _likedGlowColor.B + 20));
                canvas.DrawPath(_heartPath, _strokePaint);
            }
            else
            {
                float idleGlow = _isLight ? 0.14f : 0.24f;
                int glowAlpha = Math.Clamp((int)((idleGlow + 0.10f * breath) * 255f), 16, 92);
                _glowPaint.Color = Color.Argb(glowAlpha, _outlineColor.R, _outlineColor.G, _outlineColor.B);
                canvas.DrawPath(_heartPath, _glowPaint);

                int mainAlpha = Math.Clamp((int)((0.76f + 0.18f * breath) * 255f), 120, 250);
                _strokePaint.Color = Color.Argb(mainAlpha, _outlineColor.R, _outlineColor.G, _outlineColor.B);
                canvas.DrawPath(_heartPath, _strokePaint);
            }
        }

        private void BuildHeartPath(float cx, float cy, float s)
        {
            _heartPath.Reset();
            float topY = cy - s * 0.30f;
            float bottomY = cy + s * 0.96f;

            _heartPath.MoveTo(cx, bottomY);

            // Левая половина
            _heartPath.CubicTo(
                cx - s * 1.18f, cy + s * 0.22f,
                cx - s * 1.24f, cy - s * 0.86f,
                cx - s * 0.44f, cy - s * 0.88f);
            _heartPath.CubicTo(
                cx - s * 0.16f, cy - s * 0.88f,
                cx - s * 0.04f, cy - s * 0.60f,
                cx, topY);

            // Правая половина
            _heartPath.CubicTo(
                cx + s * 0.04f, cy - s * 0.60f,
                cx + s * 0.16f, cy - s * 0.88f,
                cx + s * 0.44f, cy - s * 0.88f);
            _heartPath.CubicTo(
                cx + s * 1.24f, cy - s * 0.86f,
                cx + s * 1.18f, cy + s * 0.22f,
                cx, bottomY);

            _heartPath.Close();
        }
    }
}