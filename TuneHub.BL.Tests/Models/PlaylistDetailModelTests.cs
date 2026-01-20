using TuneHub.BL.Models.Playlist;
using Xunit;

namespace TuneHub.BL.Tests.Models;

public class PlaylistDetailModelTests
{
    [Fact]
    public void PlaylistDetailModel_Empty_ShouldHaveDefaultValues()
    {
        // Act
        var model = PlaylistDetailModel.Empty;

        // Assert
        Assert.NotNull(model);
        Assert.Equal(string.Empty, model.Name);
        Assert.Equal(string.Empty, model.Description);
        Assert.Equal(string.Empty, model.ArtUrl);
        Assert.Empty(model.Tracks);
    }

    [Fact]
    public void PlaylistDetailModel_SetProperties_ShouldSetCorrectly()
    {
        // Arrange & Act
        var model = new PlaylistDetailModel
        {
            Name = "My Playlist",
            Description = "Some description",
            ArtUrl = "http://example.com/art.png"
        };

        // Assert
        Assert.Equal("My Playlist", model.Name);
        Assert.Equal("Some description", model.Description);
        Assert.Equal("http://example.com/art.png", model.ArtUrl);
        Assert.Empty(model.Tracks);
    }
}
