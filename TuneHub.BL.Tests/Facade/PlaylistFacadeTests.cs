using System;
using System.Linq;
using System.Threading.Tasks;
using TuneHub.BL.Facades;
using TuneHub.BL.Models.Playlist;
using TuneHub.Common.Tests.Seeds;
using Xunit;
using Xunit.Abstractions;

namespace TuneHub.BL.Tests.Facade;

public class PlaylistFacadeTests : FacadeTestsBase
{
    private readonly PlaylistFacade _facade;

    public PlaylistFacadeTests(ITestOutputHelper output) : base(output)
    {
        _facade = new PlaylistFacade(UnitOfWorkFactory, PlaylistModelMapper);
    }

    [Fact]
    public async Task GetAsync_ReturnsCorrectPlaylist()
    {
        var model = await _facade.GetByIdAsync(PlaylistSeeds.PlaylistEntity1.Id);

        Assert.NotNull(model);
        Assert.Equal(PlaylistSeeds.PlaylistEntity1.Name, model!.Name);
        Assert.Equal(PlaylistSeeds.PlaylistEntity1.Description, model.Description);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsNonEmptyList()
    {
        var models = await _facade.GetAll();
        Assert.NotEmpty(models);
    }

    [Fact]
    public async Task CreateAsync_Playlist_Created()
    {
        // Arrange
        var model = new PlaylistDetailModel
        {
            Name = "Morning Vibes",
            Description = "Chill tracks for the morning",
            ArtUrl = "https://example.com/morning.jpg"
        };

        // Act
        var result = await _facade.SaveAsync(model);

        // Assert
        var retrieved = await _facade.GetByIdAsync(result.Id);
        Assert.NotNull(retrieved);
        Assert.Equal(model.Name, retrieved!.Name);
        Assert.Equal(model.Description, retrieved.Description);
    }

    [Fact]
    public async Task UpdateAsync_Playlist_Updated()
    {
        // Arrange
        var model = await _facade.GetByIdAsync(PlaylistSeeds.PlaylistEntity1.Id);
        Assert.NotNull(model);

        model!.Name = "Updated Playlist Name";
        model.Tracks.Clear();

        // Act
        await _facade.SaveAsync(model);

        // Assert
        var updated = await _facade.GetByIdAsync(model.Id);
        Assert.Equal("Updated Playlist Name", updated!.Name);
    }

    [Fact]
    public async Task DeleteAsync_Playlist_Deleted()
    {
        // Arrange
        var model = new PlaylistDetailModel
        {
            Name = "Delete Me",
            Description = "Temporary playlist",
            ArtUrl = "https://example.com/temp.jpg"
        };

        var created = await _facade.SaveAsync(model);

        // Act
        await _facade.DeleteAsync(created.Id);

        // Assert
        var deleted = await _facade.GetByIdAsync(created.Id);
        Assert.Null(deleted);
    }
}

