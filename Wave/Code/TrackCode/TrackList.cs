using Android.Text;
using Android.Views;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;

using Wave.GeneralStructedClasses;

namespace Wave.Code.TrackCode
{
    internal sealed class TrackListAdapter : BaseAdapter<StreamTrack>
    {
        private readonly Context _context;
        private readonly IList<StreamTrack> _items;
        private readonly float _density;
        private readonly Drawable.ConstantState _darkNormal;
        private readonly Drawable.ConstantState _darkActive;
        private readonly Drawable.ConstantState _lightNormal;
        private readonly Drawable.ConstantState _lightActive;

        private string _activeTrackId = "";
        private bool _isPlaying;
        private bool _isUiActive = true;
        private bool _isLight;
        private MiniSoundWaveView? _activeWaveView;

        public TrackListAdapter(Context context, IList<StreamTrack> items, float density)
        {
            _context = context;
            _items = items;
            _density = density;

            _darkNormal = BuildRowDrawable(false, false).GetConstantState()!;
            _darkActive = BuildRowDrawable(false, true).GetConstantState()!;
            _lightNormal = BuildRowDrawable(true, false).GetConstantState()!;
            _lightActive = BuildRowDrawable(true, true).GetConstantState()!;
        }

        private GradientDrawable BuildRowDrawable(bool isLight, bool isActive)
        {
            int[] colors = isLight
                ? (isActive
                    ? new[] { Color.Argb(205, 255, 255, 255).ToArgb(), Color.Argb(175, 224, 235, 255).ToArgb() }
                    : new[] { Color.Argb(140, 255, 255, 255).ToArgb(), Color.Argb(105, 240, 246, 255).ToArgb() })
                : (isActive
                    ? new[] { Color.Argb(86, 255, 255, 255).ToArgb(), Color.Argb(46, 200, 218, 255).ToArgb() }
                    : new[] { Color.Argb(36, 255, 255, 255).ToArgb(), Color.Argb(14, 255, 255, 255).ToArgb() });

            var body = new GradientDrawable(GradientDrawable.Orientation.TopBottom, colors);
            body.SetCornerRadius(16f * _density);
            body.SetStroke(
                (int)Math.Max(1, _density),
                isLight
                    ? (isActive ? Color.Argb(145, 70, 96, 160) : Color.Argb(170, 255, 255, 255))
                    : (isActive ? Color.Argb(145, 255, 255, 255) : Color.Argb(48, 255, 255, 255)));
            return body;
        }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
            NotifyDataSetChanged();
        }

        public void SetUiActive(bool isUiActive)
        {
            if (_isUiActive == isUiActive) return;
            _isUiActive = isUiActive;
            _activeWaveView?.SetAnimating(_isPlaying && _isUiActive);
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

                holder = new TrackViewHolder(waveView, txtTitle, txtSub);
                row.Tag = holder;
            }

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

            if (!holder.HasBound || holder.LastActive != isActive || holder.LastLight != _isLight)
            {
                holder.HasBound = true;
                holder.LastActive = isActive;
                holder.LastLight = _isLight;

                if (_isLight)
                {
                    holder.Title.SetTextColor(isActive ? Color.Rgb(12, 16, 28) : Color.Rgb(24, 28, 42));
                    holder.Sub.SetTextColor(isActive ? Color.Rgb(58, 66, 90) : Color.Rgb(86, 94, 118));
                    row.Background = (isActive ? _lightActive : _lightNormal).NewDrawable(_context.Resources);
                }
                else
                {
                    holder.Title.SetTextColor(Color.Rgb(255, 255, 255));
                    holder.Sub.SetTextColor(isActive ? Color.Rgb(220, 226, 245) : Color.Rgb(186, 192, 214));
                    row.Background = (isActive ? _darkActive : _darkNormal).NewDrawable(_context.Resources);
                }
            }

            return row;
        }
    }
}
