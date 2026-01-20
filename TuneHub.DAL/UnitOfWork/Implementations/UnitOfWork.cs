
using Microsoft.EntityFrameworkCore;
using TuneHub.DAL.Entities;
using TuneHub.DAL.Mappers;
using TuneHub.DAL.Repositories.Implementations;
using TuneHub.DAL.Repositories.Interfaces;
using TuneHub.DAL.UnitOfWork.Interfaces;

namespace TuneHub.DAL.UnitOfWork.Implementations;

public sealed class UnitOfWork(DbContext dbContext) : IUnitOfWork
{
    private readonly DbContext _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

    public IRepository<TEntity> GetRepository<TEntity, TEntityMapper>()
        where TEntity : class, IEntity
        where TEntityMapper : IEntityMapper<TEntity>, new()
        => new Repository<TEntity>(_dbContext, new TEntityMapper());

    public async Task CommitAsync() => await _dbContext.SaveChangesAsync().ConfigureAwait(false);

    public async ValueTask DisposeAsync() => await _dbContext.DisposeAsync().ConfigureAwait(false);
}
