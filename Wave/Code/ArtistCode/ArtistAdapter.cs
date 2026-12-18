using Android.Text;
using Android.Views;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Wave.GeneralStructedClasses;
using Wave.Code.LiquidGlassCode;

namespace Wave.Code.ArtistCode
{
    internal sealed class ArtistListAdapter : BaseAdapter<ArtistEntry>
    {
        private readonly Context _context;
        private readonly IList<ArtistEntry> _items;
        private readonly float _density;
        private readonly LiquidBackdropController? _glassController;

        private readonly Drawable.ConstantState _darkGlassNormal;
        private readonly Drawable.ConstantState _darkGlassSelected;
        private readonly Drawable.ConstantState _lightGlassNormal;
        private readonly Drawable.ConstantState _lightGlassSelected;

        private readonly Drawable.ConstantState _darkSolidNormal;
        private readonly Drawable.ConstantState _darkSolidSelected;
        private readonly Drawable.ConstantState _lightSolidNormal;
        private readonly Drawable.ConstantState _lightSolidSelected;

        private string _selectedArtist = "";
        private bool _isLight;
        private bool _isGlassEnabled = true;

        public ArtistListAdapter(
            Context context,
            IList<ArtistEntry> items,
            float density,
            LiquidBackdropController? glassController = null)
        {
            _context = context;
            _items = items;
            _density = density;
            _glassController = glassController;

            _darkGlassNormal = BuildCardDrawable(false, false, true).GetConstantState()!;
            _darkGlassSelected = BuildCardDrawable(false, true, true).GetConstantState()!;
            _lightGlassNormal = BuildCardDrawable(true, false, true).GetConstantState()!;
            _lightGlassSelected = BuildCardDrawable(true, true, true).GetConstantState()!;

            _darkSolidNormal = BuildCardDrawable(false, false, false).GetConstantState()!;
            _darkSolidSelected = BuildCardDrawable(false, true, false).GetConstantState()!;
            _lightSolidNormal = BuildCardDrawable(true, false, false).GetConstantState()!;
            _lightSolidSelected = BuildCardDrawable(true, true, false).GetConstantState()!;
        }

        private GradientDrawable BuildCardDrawable(bool isLight, bool isSelected, bool isGlass)
        {
            int[] colors;
            Color stroke;

            if (isGlass)
            {
                colors = isLight
                    ? (isSelected
                        ? new[] { Color.Argb(135, 255, 255, 255).ToArgb(), Color.Argb(95, 214, 232, 255).ToArgb() }
                        : new[] { Color.Argb(74, 255, 255, 255).ToArgb(), Color.Argb(40, 240, 246, 255).ToArgb() })
                    : (isSelected
                        ? new[] { Color.Argb(68, 255, 255, 255).ToArgb(), Color.Argb(34, 200, 220, 255).ToArgb() }
                        : new[] { Color.Argb(24, 255, 255, 255).ToArgb(), Color.Argb(10, 255, 255, 255).ToArgb() });

                stroke = isLight
                    ? (isSelected ? Color.Argb(150, 70, 96, 160) : Color.Argb(145, 255, 255, 255))
                    : (isSelected ? Color.Argb(135, 255, 255, 255) : Color.Argb(42, 255, 255, 255));
            }
            else
            {
                colors = isLight
                    ? (isSelected
                        ? new[] { Color.Rgb(230, 239, 255).ToArgb(), Color.Rgb(216, 228, 250).ToArgb() }
                        : new[] { Color.Rgb(255, 255, 255).ToArgb(), Color.Rgb(245, 248, 253).ToArgb() })
                    : (isSelected
                        ? new[] { Color.Rgb(44, 52, 76).ToArgb(), Color.Rgb(34, 40, 60).ToArgb() }
                        : new[] { Color.Rgb(26, 30, 44).ToArgb(), Color.Rgb(20, 24, 36).ToArgb() });

                stroke = isLight
                    ? (isSelected ? Color.Rgb(120, 150, 215) : Color.Rgb(218, 226, 240))
                    : (isSelected ? Color.Rgb(96, 116, 164) : Color.Rgb(42, 48, 68));
            }

            var card = new GradientDrawable(GradientDrawable.Orientation.TopBottom, colors);
            card.SetCornerRadius(14f * _density);
            card.SetStroke((int)Math.Max(1, _density), stroke);
            return card;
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

        public void SetSelectedArtist(string artist)
        {
            if (string.Equals(_selectedArtist, artist, StringComparison.OrdinalIgnoreCase)) return;
            _selectedArtist = artist;
            NotifyDataSetChanged();
        }

        public override ArtistEntry this[int position] => _items[position];
        public override int Count => _items.Count;
        public override long GetItemId(int position) => position;

        public override View GetView(int position, View? convertView, ViewGroup? parent)
        {
            LinearLayout row;
            ArtistViewHolder holder;

            if (convertView is LinearLayout existing && existing.Tag is ArtistViewHolder vh)
            {
                row = existing;
                holder = vh;
            }
            else
            {
                row = new LinearLayout(_context)
                {
                    Orientation = Android.Widget.Orientation.Horizontal
                };
                row.SetGravity(GravityFlags.CenterVertical);
                int padH = (int)(13 * _density);
                int padV = (int)(10 * _density);
                row.SetPadding(padH, padV, padH, padV);

                var txtName = new TextView(_context)
                {
                    TextSize = 14f,
                    LayoutParameters = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
                };
                txtName.SetSingleLine(true);
                txtName.Ellipsize = TextUtils.TruncateAt.End;

                var txtCount = new TextView(_context) { TextSize = 12f };
                txtCount.SetPadding((int)(8 * _density), 0, 0, 0);

                row.AddView(txtName);
                row.AddView(txtCount);

                holder = new ArtistViewHolder(txtName, txtCount);
                if (_glassController != null)
                {
                    var artistGlass = new LiquidTrackGlassDrawable(row, _glassController, _density, 14f);
                    row.Background = artistGlass;
                    holder.Glass = artistGlass;
                }
                row.Tag = holder;
            }

            var item = _items[position];
            bool isSelected = item.IsAllItem
                ? string.IsNullOrEmpty(_selectedArtist)
                : string.Equals(item.Name, _selectedArtist, StringComparison.OrdinalIgnoreCase);

            holder.Name.Text = item.IsAllItem ? "Все артисты" : item.Name;
            holder.Count.Text = item.Count.ToString();

            if (!holder.HasBound || holder.LastSelected != isSelected || holder.LastLight != _isLight || holder.LastGlass != _isGlassEnabled)
            {
                holder.HasBound = true;
                holder.LastSelected = isSelected;
                holder.LastLight = _isLight;
                holder.LastGlass = _isGlassEnabled;

                holder.Name.SetTypeface(null, isSelected ? TypefaceStyle.Bold : TypefaceStyle.Normal);

                if (_isLight)
                {
                    holder.Name.SetTextColor(isSelected ? Color.Rgb(12, 16, 28) : Color.Rgb(34, 40, 56));
                    holder.Count.SetTextColor(Color.Rgb(88, 96, 120));
                }
                else
                {
                    holder.Name.SetTextColor(isSelected ? Color.Rgb(255, 255, 255) : Color.Rgb(230, 234, 246));
                    holder.Count.SetTextColor(Color.Rgb(176, 182, 206));
                }

                if (holder.Glass != null)
                {
                    holder.Glass.SetState(_isLight, isSelected, _isGlassEnabled);
                }
                else
                {
                    var state = _isLight
                        ? (_isGlassEnabled
                            ? (isSelected ? _lightGlassSelected : _lightGlassNormal)
                            : (isSelected ? _lightSolidSelected : _lightSolidNormal))
                        : (_isGlassEnabled
                            ? (isSelected ? _darkGlassSelected : _darkGlassNormal)
                            : (isSelected ? _darkSolidSelected : _darkSolidNormal));
                    row.Background = state.NewDrawable(_context.Resources);
                }
            }

            return row;
        }
    }
}