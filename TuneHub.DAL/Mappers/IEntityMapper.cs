
using TuneHub.DAL.Entities;
namespace TuneHub.DAL.Mappers;

public interface IEntityMapper<in TEntity> where TEntity : IEntity
{
    void MapToExistingEntity(TEntity existingEntity, TEntity newEntity);
}
