namespace TuneHub.DAL.Entities;

public record PlaylistEntity : EntityProperties
{
    public ICollection<PlaylistTrackEntity> Tracks { get; set; } = new List<PlaylistTrackEntity>();
}
