
using TuneHub.DAL.Entities;

namespace TuneHub.DAL.Mappers;

public class TrackEntityMapper : IEntityMapper<TrackEntity>
{
    public void MapToExistingEntity(TrackEntity existingEntity, TrackEntity newEntity)
    {
        existingEntity.Name = newEntity.Name;
        existingEntity.Description = newEntity.Description;
        existingEntity.Artist = newEntity.Artist;
        existingEntity.Duration = newEntity.Duration;
        existingEntity.Category = newEntity.Category;
        existingEntity.Url = newEntity.Url;
        existingEntity.ArtUrl = newEntity.ArtUrl;
    }
}
