
using TuneHub.DAL.Entities;

namespace TuneHub.DAL.Mappers;

public class PlaylistTrackEntityMapper : IEntityMapper<PlaylistTrackEntity>
{
    public void MapToExistingEntity(PlaylistTrackEntity existingEntity, PlaylistTrackEntity newEntity)
    {
        existingEntity.PlaylistId = newEntity.PlaylistId;
        existingEntity.TrackId = newEntity.TrackId;
        existingEntity.DateAdded = newEntity.DateAdded;
    }
}
