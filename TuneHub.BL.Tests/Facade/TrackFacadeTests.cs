using System;
using System.Linq;
using System.Threading.Tasks;
using TuneHub.BL.Facades;
using TuneHub.BL.Models.Track;
using TuneHub.Common.Tests.Seeds;
using Xunit;
using Xunit.Abstractions;

namespace TuneHub.BL.Tests.Facade;

public class TrackFacadeTests : FacadeTestsBase
{
    private readonly TrackFacade _facade;

    public TrackFacadeTests(ITestOutputHelper output) : base(output)
    {
        _facade = new TrackFacade(UnitOfWorkFactory, TrackModelMapper);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectTrack()
    {
        var model = await _facade.GetByIdAsync(TrackSeeds.FutureBass.Id);

        Assert.NotNull(model);
        Assert.Equal("Future Bass Anthem", model!.Name);
        Assert.Equal("DJ Future", model.Artist);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsNonEmptyList()
    {
        var models = await _facade.GetAll();
        Assert.NotEmpty(models);
    }

    [Fact]
    public async Task CreateAsync_Track_Created()
    {
        // Arrange
        var model = new TrackDetailModel
        {
            Name = "Testovací track",
            Artist = "Test Artist",
            Description = "Test Description",
            Duration = 3.14,
            Category = DAL.Enums.Category.HipHop,
            Url = "https://example.com/test-track.mp3",
            ArtUrl = "https://example.com/test-art.jpg"
        };

        // Act
        var result = await _facade.SaveAsync(model);

        // Assert
        var retrieved = await _facade.GetByIdAsync(result.Id);
        Assert.NotNull(retrieved);
        Assert.Equal(model.Name, retrieved!.Name);
        Assert.Equal(model.Artist, retrieved.Artist);
    }

    [Fact]
    public async Task UpdateAsync_Track_Updated()
    {
        // Arrange
        var model = await _facade.GetByIdAsync(TrackSeeds.JazzNights.Id);
        Assert.NotNull(model);

        model!.Name = "Jazz After Midnight";

        // Act
        await _facade.SaveAsync(model);

        // Assert
        var updated = await _facade.GetByIdAsync(model.Id);
        Assert.Equal("Jazz After Midnight", updated!.Name);
    }

    [Fact]
    public async Task DeleteAsync_Track_Deleted()
    {
        // Arrange
        var model = new TrackDetailModel
        {
            Name = "Delete Me",
            Artist = "Ghost",
            Description = "To be deleted",
            Duration = 2.5,
            Category = DAL.Enums.Category.Others,
            Url = "https://example.com/delete.mp3",
            ArtUrl = "https://example.com/delete.jpg"
        };

        var created = await _facade.SaveAsync(model);

        // Act
        await _facade.DeleteAsync(created.Id);

        // Assert
        var deleted = await _facade.GetByIdAsync(created.Id);
        Assert.Null(deleted);
    }
}
