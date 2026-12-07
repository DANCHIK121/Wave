using Android.Views;

namespace Wave.Code.SystemBarCode
{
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

            int sysTop;
            int sysBottom;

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
}
