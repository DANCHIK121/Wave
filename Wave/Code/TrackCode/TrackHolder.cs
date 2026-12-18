using Android.Views;
using Android.Animation;

namespace Wave.Code.TrackCode
{
    internal sealed class TrackViewHolder : Java.Lang.Object
    {
        private RowAnimUpdateListener? _animListener;

        public MiniSoundWaveView Wave { get; }
        public TextView Title { get; }
        public TextView Sub { get; }
        public bool HasBound { get; set; }
        public bool LastActive { get; set; }
        public bool LastLight { get; set; }
        public bool LastGlass { get; set; }
        public bool IsEntering { get; set; }
        public LiquidTrackGlassDrawable? Glass { get; set; }
        public View? HostRow { get; set; }

        public TrackViewHolder(MiniSoundWaveView wave, TextView title, TextView sub)
        {
            Wave = wave;
            Title = title;
            Sub = sub;
        }

        public ValueAnimator.IAnimatorUpdateListener GetAnimListener(LiquidBackdropController? controller)
        {
            _animListener ??= new RowAnimUpdateListener(this, controller);
            return _animListener;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animListener?.Dispose();
                _animListener = null;
                HostRow = null;
            }
            base.Dispose(disposing);
        }

        private sealed class RowAnimUpdateListener : Java.Lang.Object, ValueAnimator.IAnimatorUpdateListener
        {
            private readonly TrackViewHolder _holder;
            private readonly LiquidBackdropController? _controller;

            public RowAnimUpdateListener(TrackViewHolder holder, LiquidBackdropController? controller)
            {
                _holder = holder;
                _controller = controller;
            }

            public void OnAnimationUpdate(ValueAnimator animation)
            {
                _holder.HostRow?.Invalidate();
                _controller?.InvalidateGlass();
            }
        }
    }
}