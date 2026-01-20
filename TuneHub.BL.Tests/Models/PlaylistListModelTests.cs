using TuneHub.BL.Models.Playlist;
using Xunit;

namespace TuneHub.BL.Tests.Models;

public class PlaylistListModelTests
{
    [Fact]
    public void PlaylistListModel_Empty_ShouldHaveDefaultValues()
    {
        // Act
        var model = PlaylistListModel.Empty;

        // Assert
        Assert.NotNull(model);
        Assert.Equal(string.Empty, model.Name);
        Assert.Equal(string.Empty, model.ArtUrl);
    }

    [Fact]
    public void PlaylistListModel_SetProperties_ShouldSetCorrectly()
    {
        // Arrange & Act
        var model = new PlaylistListModel
        {
            Name = "Workout Mix",
            ArtUrl = "http://example.com/cover.png"
        };

        // Assert
        Assert.Equal("Workout Mix", model.Name);
        Assert.Equal("http://example.com/cover.png", model.ArtUrl);
    }
}
