
using TuneHub.DAL.Entities;

namespace TuneHub.DAL.Mappers;

public class PlaylistEntityMapper : IEntityMapper<PlaylistEntity>
{
    public void MapToExistingEntity(PlaylistEntity existingEntity, PlaylistEntity newEntity)
    {
        existingEntity.Name = newEntity.Name;
        existingEntity.Description = newEntity.Description;
        existingEntity.ArtUrl = newEntity.ArtUrl;
        existingEntity.Tracks = newEntity.Tracks;
    }
}
