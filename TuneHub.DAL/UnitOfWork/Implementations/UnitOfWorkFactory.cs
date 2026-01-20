
using Microsoft.EntityFrameworkCore;
using TuneHub.DAL.UnitOfWork.Interfaces;

namespace TuneHub.DAL.UnitOfWork.Implementations;

public class UnitOfWorkFactory(IDbContextFactory<TuneHubDbContext> dbContextFactory) : IUnitOfWorkFactory
{
    public IUnitOfWork Create() => new UnitOfWork(dbContextFactory.CreateDbContext());
}
