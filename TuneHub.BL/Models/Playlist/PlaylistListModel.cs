
namespace TuneHub.BL.Models.Playlist;

public record PlaylistListModel : ModelBase
{
    public required string Name { get; set; }
    public string ArtUrl { get; set; } = string.Empty;

    public static PlaylistListModel Empty => new() { Name = string.Empty, ArtUrl = string.Empty };
}
