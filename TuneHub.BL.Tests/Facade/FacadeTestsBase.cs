// Copyright (c) .NET Foundation and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
//

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TuneHub.DAL;
using TuneHub.DAL.Factories;
using TuneHub.DAL.UnitOfWork;
using TuneHub.BL.Mappers;
using TuneHub.Common.Tests;
using TuneHub.Common.Tests.Seeds;
using TuneHub.DAL.UnitOfWork.Implementations;
using Xunit;
using Xunit.Abstractions;

namespace TuneHub.BL.Tests.Facade;

public class FacadeTestsBase : IAsyncLifetime
{
    protected FacadeTestsBase(ITestOutputHelper output)
    {
        var converter = new XUnitTestOutputConverter(output);
        Console.SetOut(converter);

        DbContextFactory = new DbContextSqlLiteFactory(GetType().FullName!);

        PlaylistTrackModelMapper = new PlaylistTrackModelMapper();
        TrackModelMapper = new TrackModelMapper();
        PlaylistModelMapper = new PlaylistModelMapper(PlaylistTrackModelMapper);

        UnitOfWorkFactory = new UnitOfWorkFactory(DbContextFactory);
    }

    protected IDbContextFactory<TuneHubDbContext> DbContextFactory { get; }

    protected TrackModelMapper TrackModelMapper { get; }
    protected PlaylistModelMapper PlaylistModelMapper { get; }
    protected PlaylistTrackModelMapper PlaylistTrackModelMapper { get; }

    protected UnitOfWorkFactory UnitOfWorkFactory { get; }

    public async Task InitializeAsync()
    {
        await using var dbContext = await DbContextFactory.CreateDbContextAsync();
        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();

        dbContext.SeedTracks()
            .SeedPlaylists()
            .SeedPlaylistTracks();

        await dbContext.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await using var dbContext = await DbContextFactory.CreateDbContextAsync();
        await dbContext.Database.EnsureDeletedAsync();
    }
}

