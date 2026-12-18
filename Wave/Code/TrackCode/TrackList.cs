using Android.Text;
using Android.Views;
using Android.Widget;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;

using Wave.Code;
using Wave.GeneralStructedClasses;

namespace Wave.Code.TrackCode
{
    internal sealed class TrackListAdapter : BaseAdapter<StreamTrack>
    {
        private readonly Context _context;
        private readonly IList<StreamTrack> _items;
        private readonly float _density;
        private readonly LiquidBackdropController? _glassController;

        private readonly Drawable.ConstantState _darkGlassNormal;
        private readonly Drawable.ConstantState _darkGlassActive;
        private readonly Drawable.ConstantState _lightGlassNormal;
        private readonly Drawable.ConstantState _lightGlassActive;

        private readonly Drawable.ConstantState _darkSolidNormal;
        private readonly Drawable.ConstantState _darkSolidActive;
        private readonly Drawable.ConstantState _lightSolidNormal;
        private readonly Drawable.ConstantState _lightSolidActive;

        private string _activeTrackId = "";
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
                    Orientation = Android.Widget.Orientation.Vertical
                };
                int padH = (int)(16 * _density);
                int padV = (int)(12 * _density);
                row.SetPadding(padH, padV, padH, padV);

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

                row.AddView(titleRow);
                row.AddView(txtSub);

                holder = new TrackViewHolder(waveView, txtTitle, txtSub)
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
    }
}