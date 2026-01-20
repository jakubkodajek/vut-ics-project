using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TuneHub.DAL.Factories;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TuneHubDbContext>
{
    private readonly DbContextSqlLiteFactory _dbContextSqLiteFactory = new("tunehub.db");

    public TuneHubDbContext CreateDbContext(string[] args) => _dbContextSqLiteFactory.CreateDbContext();
}

