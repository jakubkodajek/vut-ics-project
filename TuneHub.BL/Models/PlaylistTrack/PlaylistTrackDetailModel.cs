
using TuneHub.DAL.Enums;

namespace TuneHub.BL.Models.PlaylistTrack;

public record PlaylistTrackDetailModel : ModelBase
{
    public required Guid TrackId { get; set; }
    public required string TrackName { get; set; }
    public required string TrackArtist { get; set; }
    public string TrackDescription { get; set; } = string.Empty;
    public required double TrackDuration { get; set; }
    public required Category TrackCategory { get; set; }
    public required string TrackUrl { get; set; }
    public string TrackArtUrl { get; set; } = string.Empty;

    public required DateTimeOffset DateAdded { get; set; }

    public static PlaylistTrackDetailModel Empty = new()
    {
        Id = Guid.NewGuid(),
        TrackId = Guid.NewGuid(),
        TrackName = string.Empty,
        TrackArtist = string.Empty,
        TrackDescription = string.Empty,
        TrackDuration = 0,
        TrackCategory = Category.Others,
        TrackUrl = string.Empty,
        TrackArtUrl = string.Empty,
        DateAdded = DateTimeOffset.Now,
    };

}
