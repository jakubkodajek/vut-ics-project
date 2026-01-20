using TuneHub.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using TuneHub.Common.Tests;
using Xunit;
using Xunit.Abstractions;
using TuneHub.Common.Tests.Seeds;

namespace TuneHub.DAL.Tests;

public class DbContextPlaylistTrackTests(ITestOutputHelper output) : DbContextTestsBase(output)
{
    // CREATE
    [Fact]
    public async Task Add_PlaylistTrack_WithUnknownPlaylistIdAndTrackId_ThrowsException()
    {
        // Arrange
        var entity = new PlaylistTrackEntity
        {
            Id = Guid.NewGuid(),
            PlaylistId = Guid.NewGuid(),
            TrackId = Guid.NewGuid(),
            DateAdded = DateTimeOffset.UtcNow,
            Playlist = null!,
            Track = null!
        };

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            TuneHubDbContextSUT.PlaylistTracks.Add(entity);
            await TuneHubDbContextSUT.SaveChangesAsync();
        });
    }

    // READ
    [Fact]
    public async Task GetAll_PlaylistTracks_ForPlaylist()
    {
        // Act
        var playlistTracks = await TuneHubDbContextSUT.PlaylistTracks
            .Where(pt => pt.PlaylistId == PlaylistSeeds.PlaylistEntity1.Id)
            .ToArrayAsync();

        // Assert
        Assert.Contains(PlaylistTrackSeeds.PlaylistTrackEntity1 with { Playlist = null!, Track = null! }, playlistTracks);
        Assert.Contains(PlaylistTrackSeeds.PlaylistTrackEntity2 with { Playlist = null!, Track = null! }, playlistTracks);
    }

    [Fact]
    public async Task GetAll_PlaylistTracks_IncludingTracks_ForPlaylist()
    {
        // Act
        var playlistTracks = await TuneHubDbContextSUT.PlaylistTracks
            .Where(pt => pt.PlaylistId == PlaylistTrackSeeds.PlaylistTrackEntity1.PlaylistId)
            .Include(pt => pt.Track)
            .ToArrayAsync();

        // Assert
        Assert.Contains(PlaylistTrackSeeds.PlaylistTrackEntity1 with { Playlist = null! }, playlistTracks);
        Assert.Contains(PlaylistTrackSeeds.PlaylistTrackEntity2 with { Playlist = null! }, playlistTracks);
    }

    // UPDATE
    [Fact]
    public async Task Update_PlaylistTrack_Persisted()
    {
        // Arrange
        var baseEntity = PlaylistTrackSeeds.PlaylistTrackForUpdate;
        var entity = baseEntity with
        {
            DateAdded = baseEntity.DateAdded.AddDays(1),
            Playlist = null!,
            Track = null!
        };

        // Act
        TuneHubDbContextSUT.PlaylistTracks.Update(entity);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        await using var dbx = await DbContextFactory.CreateDbContextAsync();
        var actualEntity = await dbx.PlaylistTracks.SingleAsync(pt => pt.Id == entity.Id);
        Assert.Equal(entity, actualEntity);
    }

    // DELETE
    [Fact]
    public async Task Delete_PlaylistTrack_Deleted()
    {
        // Arrange
        var baseEntity = PlaylistTrackSeeds.PlaylistTrackForDelete;

        // Act
        TuneHubDbContextSUT.PlaylistTracks.Remove(baseEntity);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        Assert.False(await TuneHubDbContextSUT.PlaylistTracks.AnyAsync(pt => pt.Id == baseEntity.Id));
    }

    [Fact]
    public async Task DeleteById_PlaylistTrack_Deleted()
    {
        // Arrange
        var baseEntity = PlaylistTrackSeeds.PlaylistTrackForDelete;

        // Act
        TuneHubDbContextSUT.Remove(
            TuneHubDbContextSUT.PlaylistTracks.Single(pt => pt.Id == baseEntity.Id));
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        Assert.False(await TuneHubDbContextSUT.PlaylistTracks.AnyAsync(pt => pt.Id == baseEntity.Id));
    }
}
