namespace TuneHub.DAL.Entities;

public record PlaylistTrackEntity : EntityBase
{
    public required Guid PlaylistId { get; set; }
    public required Guid TrackId { get; set; }
    public required DateTimeOffset DateAdded { get; set; }

    public required PlaylistEntity Playlist { get; init; }
    public required TrackEntity Track { get; init; }
}
