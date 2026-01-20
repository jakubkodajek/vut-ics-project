
using TuneHub.DAL.Enums;

namespace TuneHub.BL.Models.Track;

public record TrackListModel : ModelBase
{
    public required string Name { get; set; }
    public required string Artist { get; set; }
    public required double Duration { get; set; }
    public required Category Category { get; set; }
    public string ArtUrl { get; set; } = string.Empty;

    public static TrackListModel Empty => new()
    {
        Name = string.Empty,
        Artist = string.Empty,
        Duration = 0,
        Category = Category.Others,
        ArtUrl = string.Empty
    };
}
