namespace TuneHub.DAL.Entities;

public record EntityProperties : EntityBase
{
    public required string Name { get; set; }
    public string Description { get; set; } = String.Empty;
    public string ArtUrl { get; set; } = String.Empty;
}
