using Android.Widget;
using Wave.Code.LiquidGlassCode;

namespace Wave.Code.ArtistCode
{
    /// <summary>
    /// ViewHolder карточки папки скачивания с анимированной векторной стрелкой
    /// и контейнером раскрываемого списка исполнителей.
    /// </summary>
    internal sealed class ArtistViewHolder : Java.Lang.Object
    {
        public LinearLayout HeaderRow { get; }
        public TextView Name { get; }
        public TextView Count { get; }
        public FrameLayout ArrowZone { get; }
        public AnimatedChevronView Arrow { get; }
        public LinearLayout SubList { get; }
        public LiquidTrackGlassDrawable? Glass { get; set; }

        public bool HasBound { get; set; }
        public bool LastSelected { get; set; }
        public bool LastLight { get; set; }
        public bool LastGlass { get; set; }
        public string LastFolderKey { get; set; } = "";
        public bool LastExpanded { get; set; }

        public ArtistViewHolder(
            LinearLayout headerRow,
            TextView name,
            TextView count,
            FrameLayout arrowZone,
            AnimatedChevronView arrow,
            LinearLayout subList)
        {
            HeaderRow = headerRow;
            Name = name;
            Count = count;
            ArrowZone = arrowZone;
            Arrow = arrow;
            SubList = subList;
        }
    }
}
