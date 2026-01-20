
using TuneHub.DAL.Enums;

namespace TuneHub.BL.Models.PlaylistTrack;

public record PlaylistTrackListModel : ModelBase
{
    public required Guid TrackId { get; set; }
    public required string TrackName { get; set; }
    public required string TrackArtist { get; set; }
    public required double TrackDuration { get; set; }
    public required Category TrackCategory { get; set; }
    public string ArtUrl { get; set; } = string.Empty;

    public required DateTimeOffset DateAdded { get; set; }

    public static PlaylistTrackListModel Empty => new()
    {
        Id = Guid.NewGuid(),
        TrackId = Guid.NewGuid(),
        TrackName = string.Empty,
        TrackArtist = string.Empty,
        TrackDuration = 0,
        TrackCategory = Category.Others,
        ArtUrl = string.Empty,
        DateAdded = DateTimeOffset.Now,
    };

}
