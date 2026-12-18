using Wave.Code.LiquidGlassCode;

namespace Wave.Code.ArtistCode
{
    internal sealed class ArtistViewHolder : Java.Lang.Object
    {
        public TextView Name { get; }
        public TextView Count { get; }
        public LiquidTrackGlassDrawable? Glass { get; set; }
        public bool HasBound { get; set; }
        public bool LastSelected { get; set; }
        public bool LastLight { get; set; }
        public bool LastGlass { get; set; }

        public ArtistViewHolder(TextView name, TextView count)
        {
            Name = name;
            Count = count;
        }
    }
}