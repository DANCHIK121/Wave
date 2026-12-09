using Wave.Code;

namespace Wave.Code.TrackCode
{
    internal sealed class TrackViewHolder : Java.Lang.Object
    {
        public MiniSoundWaveView Wave { get; }
        public TextView Title { get; }
        public TextView Sub { get; }
        public LiquidTrackGlassDrawable? Glass { get; set; }
        public bool HasBound { get; set; }
        public bool LastActive { get; set; }
        public bool LastLight { get; set; }
        public bool LastGlass { get; set; }

        public TrackViewHolder(MiniSoundWaveView wave, TextView title, TextView sub)
        {
            Wave = wave;
            Title = title;
            Sub = sub;
        }
    }
}