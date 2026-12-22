using Android.Animation;
using Android.Content;
using Android.Graphics;
using Android.Views;
using Android.Views.Animations;

namespace Wave.Code.ArtistCode
{
    /// <summary>
    /// Векторная анимированная стрелочка раскрытия папки (без использования смайликов/эмодзи).
    /// Плавно поворачивается на 180 градусов при раскрытии и сворачивании списка исполнителей.
    /// </summary>
    internal sealed class AnimatedChevronView : View
    {
        private readonly Paint _paint;
        private readonly Android.Graphics.Path _path;
        private readonly float _density;
        private float _rotationDeg;
        private ValueAnimator? _animator;

        public AnimatedChevronView(Context context, float density) : base(context)
        {
            _density = density;
            _path = new Android.Graphics.Path();
            _paint = new Paint(PaintFlags.AntiAlias)
            {
                StrokeWidth = Math.Max(1.6f * density, 2.2f),
                StrokeCap = Paint.Cap.Round,
                StrokeJoin = Paint.Join.Round
            };
            _paint.SetStyle(Paint.Style.Stroke);
            _paint.Color = Color.Rgb(192, 198, 224);
        }

        /// <summary>Обновляет цвет векторной стрелки под текущую тему приложения.</summary>
        public void SetColor(Color color)
        {
            if (_paint.Color == color) return;
            _paint.Color = color;
            Invalidate();
        }

        /// <summary>Задаёт состояние раскрытия (вниз/вверх) с плавной анимацией или мгновенно.</summary>
        public void SetExpanded(bool expanded, bool animate)
        {
            float target = expanded ? 180f : 0f;
            _animator?.Cancel();

            if (!animate || Math.Abs(_rotationDeg - target) < 0.5f)
            {
                _rotationDeg = target;
                Invalidate();
                return;
            }

            _animator = ValueAnimator.OfFloat(_rotationDeg, target);
            _animator.SetDuration(240);
            _animator.SetInterpolator(new DecelerateInterpolator(1.7f));
            _animator.Update += (_, e) =>
            {
                if (e.Animation?.AnimatedValue is Java.Lang.Float f)
                {
                    _rotationDeg = f.FloatValue();
                    Invalidate();
                }
            };
            _animator.Start();
        }

        protected override void OnDraw(Canvas? canvas)
        {
            if (canvas == null) return;
            base.OnDraw(canvas);

            float cx = Width / 2f;
            float cy = Height / 2f;
            float halfW = Math.Min(Width, Height) * 0.25f;
            float halfH = halfW * 0.55f;

            _path.Reset();
            _path.MoveTo(cx - halfW, cy - halfH * 0.6f);
            _path.LineTo(cx, cy + halfH);
            _path.LineTo(cx + halfW, cy - halfH * 0.6f);

            canvas.Save();
            canvas.Rotate(_rotationDeg, cx, cy);
            canvas.DrawPath(_path, _paint);
            canvas.Restore();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animator?.Cancel();
                _animator?.Dispose();
                _animator = null;
                _paint.Dispose();
                _path.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
