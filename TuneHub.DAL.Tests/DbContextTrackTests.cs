using TuneHub.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using TuneHub.Common.Tests;
using TuneHub.DAL.Enums;
using Xunit;
using Xunit.Abstractions;
using TuneHub.Common.Tests.Seeds;

namespace TuneHub.DAL.Tests;

public class DbContextTrackTests(ITestOutputHelper output) : DbContextTestsBase(output)
{
    // CREATE
    [Fact]
    public async Task AddNew_Track_Persisted()
    {
        // Arrange
        TrackEntity entity = new()
        {
            Id = Guid.NewGuid(),
            Name = "New Track",
            Artist = "Test Artist",
            Duration = 3.0,
            Url = "https://example.com/new-track.mp3",
            Category = Category.Funk
        };

        // Act
        TuneHubDbContextSUT.Tracks.Add(entity);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        await using var dbx = await DbContextFactory.CreateDbContextAsync();
        var actualEntity = await dbx.Tracks.SingleAsync(t => t.Id == entity.Id);

        Assert.Equal(entity, actualEntity);
    }

    [Fact]
    public async Task AddDuplicateId_Track_ThrowsException()
    {
        // Arrange
        var entity = TrackSeeds.FutureBass with { };

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            TuneHubDbContextSUT.Tracks.Add(entity);
            await TuneHubDbContextSUT.SaveChangesAsync();
        });
    }

    // READ
    [Fact]
    public async Task GetAll_Tracks_ContainsSeededTracks()
    {
        // Act
        var entities = await TuneHubDbContextSUT.Tracks.ToListAsync();

        // Assert
        Assert.Contains(entities, t => t.Id == TrackSeeds.FutureBass.Id);
        Assert.Contains(entities, t => t.Id == TrackSeeds.ClassicalSymphony.Id);
    }

    [Fact]
    public async Task GetById_Track_SeededTrackRetrieved()
    {
        // Act
        var entity = await TuneHubDbContextSUT.Tracks.SingleAsync(t => t.Id == TrackSeeds.FutureBass.Id);

        // Assert
        DeepAssert.Equal(TrackSeeds.FutureBass, entity);
    }

    // UPDATE
    [Fact]
    public async Task Update_Track_Persisted()
    {
        // Arrange
        var baseEntity = TrackSeeds.FutureBass;
        var entity = baseEntity with
        {
            Name = baseEntity.Name + " Remix",
            Duration = baseEntity.Duration + 3.2,
        };

        // Act
        TuneHubDbContextSUT.Tracks.Update(entity);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        await using var dbx = await DbContextFactory.CreateDbContextAsync();
        var actualEntity = await dbx.Tracks.SingleAsync(t => t.Id == entity.Id);

        DeepAssert.Equal(entity, actualEntity);
    }

    // DELETE
    [Fact]
    public async Task Delete_Track_InPlaylist_ThrowsException()
    {
        // Arrange
        var entityBase = TrackSeeds.FutureBass;

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            TuneHubDbContextSUT.Tracks.Remove(entityBase);
            await TuneHubDbContextSUT.SaveChangesAsync();
        });
    }

    [Fact]
    public async Task Delete_Track_NonExisting_ThrowsException()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            var entityToDelete = await TuneHubDbContextSUT.Tracks.SingleAsync(t => t.Id == nonExistingId);
            TuneHubDbContextSUT.Tracks.Remove(entityToDelete);
            await TuneHubDbContextSUT.SaveChangesAsync();
        });
    }

    [Fact]
    public async Task Delete_Track_InPlaylist_TrackRemains()
    {
        // Arrange
        var entityBase = TrackSeeds.FutureBass;

        // Act
        try
        {
            TuneHubDbContextSUT.Tracks.Remove(entityBase);
            await TuneHubDbContextSUT.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Assert
            await using var dbx = await DbContextFactory.CreateDbContextAsync();
            var exists = await dbx.Tracks.AnyAsync(t => t.Id == entityBase.Id);

            Assert.True(exists);
        }
    }

    // SEARCH
    [Fact]
    public async Task Search_Track_ByName_ReturnsCorrectTrack()
    {
        // Arrange
        var expectedTrackName = TrackSeeds.FutureBass.Name;

        // Act
        var foundTracks = await TuneHubDbContextSUT.Tracks
            .Where(t => t.Name.Contains(expectedTrackName))
            .ToListAsync();

        // Assert
        Assert.Contains(foundTracks, t => t.Id == TrackSeeds.FutureBass.Id);
    }

    [Fact]
    public async Task Search_Track_NonExistent_ReturnsNoTrack()
    {
        // Arrange
        var nonExistentTrackName = "Non Existent Track";

        // Act
        var foundTracks = await TuneHubDbContextSUT.Tracks
            .Where(t => t.Name.Contains(nonExistentTrackName))
            .ToListAsync();

        // Assert
        Assert.Empty(foundTracks);
    }
}
