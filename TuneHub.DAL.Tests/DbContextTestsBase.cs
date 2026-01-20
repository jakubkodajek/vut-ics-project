using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;
using TuneHub.Common.Tests;
using TuneHub.Common.Tests.Seeds;
using TuneHub.DAL.Factories;
using Xunit;
using Xunit.Abstractions;

namespace TuneHub.DAL.Tests;

public class DbContextTestsBase : IAsyncLifetime
{
    protected DbContextTestsBase(ITestOutputHelper output)
    {
        XUnitTestOutputConverter converter = new(output);
        Console.SetOut(converter);

        DbContextFactory = new DbContextSqlLiteFactory(GetType().FullName);
        TuneHubDbContextSUT = DbContextFactory.CreateDbContext();
    }

    protected IDbContextFactory<TuneHubDbContext> DbContextFactory { get; }
    protected TuneHubDbContext TuneHubDbContextSUT { get; }

    public async Task InitializeAsync()
    {
        await TuneHubDbContextSUT.Database.EnsureDeletedAsync();
        await TuneHubDbContextSUT.Database.EnsureCreatedAsync();

        await using var dbx = await DbContextFactory.CreateDbContextAsync();
        dbx
            .SeedTracks()
            .SeedPlaylists()
            .SeedPlaylistTracks();
        await dbx.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await TuneHubDbContextSUT.Database.EnsureDeletedAsync();
        await TuneHubDbContextSUT.DisposeAsync();
    }
}
