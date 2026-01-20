using TuneHub.DAL.Enums;

namespace TuneHub.DAL.Entities;

public record TrackEntity : EntityProperties
{
    public required string Artist { get; set; }
    public required double Duration { get; set; }
    public required Category Category { get; set; }
    public required string Url { get; set; }
}
