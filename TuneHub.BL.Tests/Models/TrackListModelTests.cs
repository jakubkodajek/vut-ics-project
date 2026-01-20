using TuneHub.BL.Models.Track;
using TuneHub.DAL.Enums;
using Xunit;

namespace TuneHub.BL.Tests.Models.Track;

public class TrackListModelTests
{
    [Fact]
    public void Empty_ShouldHaveDefaultValues()
    {
        // Act
        var model = TrackListModel.Empty;

        // Assert
        Assert.Equal(string.Empty, model.Name);
        Assert.Equal(string.Empty, model.Artist);
        Assert.Equal(0, model.Duration);
        Assert.Equal(Category.Others, model.Category);
        Assert.Equal(string.Empty, model.ArtUrl);
    }

    [Fact]
    public void Can_Set_Properties()
    {
        // Arrange
        var model = new TrackListModel
        {
            Name = "List Track",
            Artist = "List Artist",
            Duration = 4.2,
            Category = Category.Rock,
            ArtUrl = "http://example.com/list-art.jpg"
        };

        // Assert
        Assert.Equal("List Track", model.Name);
        Assert.Equal("List Artist", model.Artist);
        Assert.Equal(4.2, model.Duration);
        Assert.Equal(Category.Rock, model.Category);
        Assert.Equal("http://example.com/list-art.jpg", model.ArtUrl);
    }
}
