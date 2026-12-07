namespace Wave.GeneralStructedClasses
{
    public sealed class StreamTrack
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Artist { get; set; } = "";
        public string Folder { get; set; } = "";
        public string StreamUrl { get; set; } = "";
    }

    public sealed class ArtistEntry
    {
        public int Count { get; set; }
        public bool IsAllItem { get; set; }
        public string Name { get; set; } = "";
    }
}
