namespace TuneHub.DAL.Entities;

public record EntityBase : IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}
