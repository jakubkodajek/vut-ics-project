using TuneHub.BL.Models.Track;
using TuneHub.DAL.Enums;
using Xunit;

namespace TuneHub.BL.Tests.Models.Track;

public class TrackDetailModelTests
{
    [Fact]
    public void Empty_ShouldHaveDefaultValues()
    {
        // Act
        var model = TrackDetailModel.Empty;

        // Assert
        Assert.NotEqual(Guid.Empty, model.Id);
        Assert.Equal(string.Empty, model.Name);
        Assert.Equal(string.Empty, model.Artist);
        Assert.Equal(string.Empty, model.Description);
        Assert.Equal(0, model.Duration);
        Assert.Equal(Category.Others, model.Category);
        Assert.Equal(string.Empty, model.Url);
        Assert.Equal(string.Empty, model.ArtUrl);
    }

    [Fact]
    public void Can_Set_Properties()
    {
        // Arrange
        var id = Guid.NewGuid();
        var model = new TrackDetailModel
        {
            Id = id,
            Name = "Test Track",
            Artist = "Test Artist",
            Description = "Test Description",
            Duration = 3.5,
            Category = Category.Pop,
            Url = "http://example.com/track.mp3",
            ArtUrl = "http://example.com/art.jpg"
        };

        // Assert
        Assert.Equal(id, model.Id);
        Assert.Equal("Test Track", model.Name);
        Assert.Equal("Test Artist", model.Artist);
        Assert.Equal("Test Description", model.Description);
        Assert.Equal(3.5, model.Duration);
        Assert.Equal(Category.Pop, model.Category);
        Assert.Equal("http://example.com/track.mp3", model.Url);
        Assert.Equal("http://example.com/art.jpg", model.ArtUrl);
    }
}
