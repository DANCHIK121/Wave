using Android.Text;
using Android.Views;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Wave.GeneralStructedClasses;

namespace Wave.Code.ArtistCode
{
    internal sealed class ArtistListAdapter : BaseAdapter<ArtistEntry>
    {
        private readonly Context _context;
        private readonly IList<ArtistEntry> _items;
        private readonly float _density;
        private readonly Drawable.ConstantState _darkNormal;
        private readonly Drawable.ConstantState _darkSelected;
        private readonly Drawable.ConstantState _lightNormal;
        private readonly Drawable.ConstantState _lightSelected;

        private string _selectedArtist = "";
        private bool _isLight;

        public ArtistListAdapter(Context context, IList<ArtistEntry> items, float density)
        {
            _context = context;
            _items = items;
            _density = density;

            _darkNormal = BuildCardDrawable(false, false).GetConstantState()!;
            _darkSelected = BuildCardDrawable(false, true).GetConstantState()!;
            _lightNormal = BuildCardDrawable(true, false).GetConstantState()!;
            _lightSelected = BuildCardDrawable(true, true).GetConstantState()!;
        }

        private GradientDrawable BuildCardDrawable(bool isLight, bool isSelected)
        {
            int[] colors = isLight
                ? (isSelected
                    ? new[] { Color.Argb(215, 255, 255, 255).ToArgb(), Color.Argb(185, 224, 235, 255).ToArgb() }
                    : new[] { Color.Argb(135, 255, 255, 255).ToArgb(), Color.Argb(95, 244, 248, 255).ToArgb() })
                : (isSelected
                    ? new[] { Color.Argb(78, 255, 255, 255).ToArgb(), Color.Argb(42, 210, 224, 255).ToArgb() }
                    : new[] { Color.Argb(30, 255, 255, 255).ToArgb(), Color.Argb(12, 255, 255, 255).ToArgb() });

            var card = new GradientDrawable(GradientDrawable.Orientation.TopBottom, colors);
            card.SetCornerRadius(14f * _density);
            card.SetStroke(
                (int)Math.Max(1, _density),
                isLight
                    ? (isSelected ? Color.Argb(140, 70, 96, 160) : Color.Argb(150, 255, 255, 255))
                    : (isSelected ? Color.Argb(130, 255, 255, 255) : Color.Argb(38, 255, 255, 255)));
            return card;
        }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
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
                row.Tag = holder;
            }

            var item = _items[position];
            bool isSelected = item.IsAllItem
                ? string.IsNullOrEmpty(_selectedArtist)
                : string.Equals(item.Name, _selectedArtist, StringComparison.OrdinalIgnoreCase);

            holder.Name.Text = item.IsAllItem ? "Все артисты" : item.Name;
            holder.Count.Text = item.Count.ToString();

            if (!holder.HasBound || holder.LastSelected != isSelected || holder.LastLight != _isLight)
            {
                holder.HasBound = true;
                holder.LastSelected = isSelected;
                holder.LastLight = _isLight;

                holder.Name.SetTypeface(null, isSelected ? TypefaceStyle.Bold : TypefaceStyle.Normal);

                if (_isLight)
                {
                    holder.Name.SetTextColor(isSelected ? Color.Rgb(12, 16, 28) : Color.Rgb(34, 40, 56));
                    holder.Count.SetTextColor(Color.Rgb(88, 96, 120));
                    row.Background = (isSelected ? _lightSelected : _lightNormal).NewDrawable(_context.Resources);
                }
                else
                {
                    holder.Name.SetTextColor(isSelected ? Color.Rgb(255, 255, 255) : Color.Rgb(230, 234, 246));
                    holder.Count.SetTextColor(Color.Rgb(176, 182, 206));
                    row.Background = (isSelected ? _darkSelected : _darkNormal).NewDrawable(_context.Resources);
                }
            }

            return row;
        }
    }
}
