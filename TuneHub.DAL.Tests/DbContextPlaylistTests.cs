using TuneHub.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using TuneHub.Common.Tests;
using Xunit;
using Xunit.Abstractions;
using TuneHub.Common.Tests.Seeds;

namespace TuneHub.DAL.Tests;

public class DbContextPlaylistTests(ITestOutputHelper output) : DbContextTestsBase(output)
{
    // CREATE
    [Fact]
    public async Task AddNew_Playlist_Persisted()
    {
        // Arrange
        PlaylistEntity entity = new()
        {
            Id = Guid.NewGuid(),
            Name = "My Favorite Playlist",
            Description = "A collection of my favorite tracks",
            ArtUrl = "https://example.com/my-playlist.jpg",
            Tracks = new List<PlaylistTrackEntity>()
        };

        // Act
        TuneHubDbContextSUT.Playlists.Add(entity);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        await using var dbx = await DbContextFactory.CreateDbContextAsync();
        var actualEntity = await dbx.Playlists
            .Include(p => p.Tracks)
            .SingleAsync(p => p.Id == entity.Id);

        DeepAssert.Equal(entity, actualEntity, nameof(PlaylistEntity.Tracks));
    }

    [Fact]
    public async Task AddDuplicateId_Playlist_ThrowsException()
    {
        // Arrange
        var entity = PlaylistSeeds.PlaylistEntity1 with { };

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            TuneHubDbContextSUT.Playlists.Add(entity);
            await TuneHubDbContextSUT.SaveChangesAsync();
        });
    }

    // READ
    [Fact]
    public async Task GetAll_Playlists_ContainsSeededPlaylists()
    {
        // Act
        var entities = await TuneHubDbContextSUT.Playlists.ToListAsync();

        // Assert
        Assert.Contains(entities, p => p.Id == PlaylistSeeds.PlaylistEntity1.Id);
        Assert.Contains(entities, p => p.Id == PlaylistSeeds.PlaylistEntity2.Id);
    }

    [Fact]
    public async Task GetById_Playlist_SeededPlaylistRetrieved()
    {
        // Act
        var entity = await TuneHubDbContextSUT.Playlists
            .Include(p => p.Tracks)
            .SingleAsync(p => p.Id == PlaylistSeeds.PlaylistEntity1.Id);

        // Assert
        DeepAssert.Equal(PlaylistSeeds.PlaylistEntity1, entity, nameof(PlaylistEntity.Tracks));
    }

    [Fact]
    public async Task FindByName_Playlist_ReturnsCorrectPlaylist()
    {
        // Act
        var entities = await TuneHubDbContextSUT.Playlists
            .Where(p => p.Name == PlaylistSeeds.PlaylistEntity1.Name)
            .ToListAsync();

        // Assert
        Assert.NotEmpty(entities);
        Assert.Contains(entities, p => p.Id == PlaylistSeeds.PlaylistEntity1.Id);
    }

    // UPDATE
    [Fact]
    public async Task Update_Playlist_Persisted()
    {
        // Arrange
        var baseEntity = PlaylistSeeds.PlaylistEntityForUpdate;
        var entity = baseEntity with
        {
            Name = baseEntity.Name + " Updated",
            Description = baseEntity.Description + " Updated",
        };

        // Act
        TuneHubDbContextSUT.Playlists.Update(entity);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        await using var dbx = await DbContextFactory.CreateDbContextAsync();
        var actualEntity = await dbx.Playlists.SingleAsync(p => p.Id == entity.Id);

        DeepAssert.Equal(entity, actualEntity, nameof(PlaylistEntity.Tracks));
    }

    [Fact]
    public async Task Update_Playlist_WithoutChange_NoEffect()
    {
        // Arrange
        var baseEntity = PlaylistSeeds.PlaylistEntity1;
        await using var dbx1 = await DbContextFactory.CreateDbContextAsync();
        var entityBefore = await dbx1.Playlists.AsNoTracking().SingleAsync(p => p.Id == baseEntity.Id);

        // Act
        TuneHubDbContextSUT.Playlists.Update(entityBefore);
        var affectedRows = await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        await using var dbx2 = await DbContextFactory.CreateDbContextAsync();
        var entityAfter = await dbx2.Playlists.AsNoTracking().SingleAsync(p => p.Id == baseEntity.Id);

        DeepAssert.Equal(entityBefore, entityAfter);
        Assert.Equal(1, affectedRows);
    }

    // DELETE
    [Fact]
    public async Task Delete_Playlist_PlaylistDeleted()
    {
        // Arrange
        var entityBase = PlaylistSeeds.PlaylistEntityForDelete;

        // Act
        TuneHubDbContextSUT.Playlists.Remove(entityBase);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        var exists = await TuneHubDbContextSUT.Playlists.AnyAsync(p => p.Id == entityBase.Id);
        Assert.False(exists);
    }

    [Fact]
    public async Task Delete_Playlist_WithTracks_CascadeDelete()
    {
        // Arrange
        var entityBase = PlaylistSeeds.PlaylistEntity1;

        // Act
        TuneHubDbContextSUT.Playlists.Remove(entityBase);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        var exists = await TuneHubDbContextSUT.Playlists.AnyAsync(p => p.Id == entityBase.Id);
        var trackLinksExist = await TuneHubDbContextSUT.Set<PlaylistTrackEntity>().AnyAsync(pt => pt.PlaylistId == entityBase.Id);

        Assert.False(exists);
        Assert.False(trackLinksExist);
    }

    [Fact]
    public async Task DeleteById_Playlist_PlaylistDeleted()
    {
        // Arrange
        var entityBase = PlaylistSeeds.PlaylistEntityForDelete;

        // Act
        var entityToDelete = TuneHubDbContextSUT.Playlists.Single(p => p.Id == entityBase.Id);
        TuneHubDbContextSUT.Remove(entityToDelete);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        var exists = await TuneHubDbContextSUT.Playlists.AnyAsync(p => p.Id == entityBase.Id);
        Assert.False(exists);
    }

    [Fact]
    public async Task Delete_Playlist_NonExisting_ThrowsException()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            var entityToDelete = await TuneHubDbContextSUT.Playlists.SingleAsync(p => p.Id == nonExistingId);
            TuneHubDbContextSUT.Playlists.Remove(entityToDelete);
            await TuneHubDbContextSUT.SaveChangesAsync();
        });
    }

    [Fact]
    public async Task FindByName_Playlist_NonExisting_ReturnsEmptyList()
    {
        // Act
        var entities = await TuneHubDbContextSUT.Playlists
            .Where(p => p.Name == "NonExistingPlaylist")
            .ToListAsync();

        // Assert
        Assert.Empty(entities);
    }

    [Fact]
    public async Task Update_Playlist_Description_Updated()
    {
        // Arrange
        var baseEntity = PlaylistSeeds.PlaylistEntityForUpdate;
        var entity = baseEntity with
        {
            Description = "Updated description"
        };

        // Act
        TuneHubDbContextSUT.Playlists.Update(entity);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        await using var dbx = await DbContextFactory.CreateDbContextAsync();
        var actualEntity = await dbx.Playlists.SingleAsync(p => p.Id == entity.Id);

        Assert.Equal("Updated description", actualEntity.Description);
    }

    [Fact]
    public async Task Delete_Playlist_Deleted_FromDb()
    {
        // Arrange
        var entityBase = PlaylistSeeds.PlaylistEntityForDelete;

        // Act
        TuneHubDbContextSUT.Playlists.Remove(entityBase);
        await TuneHubDbContextSUT.SaveChangesAsync();

        // Assert
        var exists = await TuneHubDbContextSUT.Playlists.AnyAsync(p => p.Id == entityBase.Id);
        Assert.False(exists, "The playlist should be deleted from the database.");
    }
}
