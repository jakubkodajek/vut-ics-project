
using TuneHub.DAL.Enums;

namespace TuneHub.BL.Models.Track;

public record TrackDetailModel : ModelBase
{
    public required string Name { get; set; }
    public required string Artist { get; set; }
    public string Description { get; set; } = string.Empty;
    public required double Duration { get; set; }
    public required Category Category { get; set; }

    public required string Url { get; set; }
    public string ArtUrl { get; set; } = string.Empty;

    public static TrackDetailModel Empty => new()
    {
        Id = Guid.NewGuid(),
        Name = string.Empty,
        Artist = string.Empty,
        Description = string.Empty,
        Duration = 0,
        Category = Category.Others,
        Url = string.Empty,
        ArtUrl = string.Empty
    };
}
