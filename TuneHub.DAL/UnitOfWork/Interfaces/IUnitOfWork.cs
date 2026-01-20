
using TuneHub.DAL.Entities;
using TuneHub.DAL.Mappers;
using TuneHub.DAL.Repositories.Interfaces;

namespace TuneHub.DAL.UnitOfWork.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IRepository<TEntity> GetRepository<TEntity, TEntityMapper>()
        where TEntity : class, IEntity
        where TEntityMapper : IEntityMapper<TEntity>, new();

    Task CommitAsync();
}
