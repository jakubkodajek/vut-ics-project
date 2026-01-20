using System;
using TuneHub.BL.Models.PlaylistTrack;
using TuneHub.DAL.Enums;
using Xunit;

namespace TuneHub.BL.Tests.Models;

public class PlaylistTrackModelTests
{
    [Fact]
    public void PlaylistTrackDetailModel_CanBeCreated()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.Now;

        // Act
        var model = new PlaylistTrackDetailModel
        {
            TrackId = id,
            TrackName = "Test Song",
            TrackArtist = "Test Artist",
            TrackDescription = "Test Description",
            TrackDuration = 123.45,
            TrackCategory = Category.Pop,
            TrackUrl = "http://test.url",
            TrackArtUrl = "http://test.art.url",
            DateAdded = now
        };

        // Assert
        Assert.Equal(id, model.TrackId);
        Assert.Equal("Test Song", model.TrackName);
        Assert.Equal("Test Artist", model.TrackArtist);
        Assert.Equal("Test Description", model.TrackDescription);
        Assert.Equal(123.45, model.TrackDuration);
        Assert.Equal(Category.Pop, model.TrackCategory);
        Assert.Equal("http://test.url", model.TrackUrl);
        Assert.Equal("http://test.art.url", model.TrackArtUrl);
        Assert.Equal(now, model.DateAdded);
    }

    [Fact]
    public void PlaylistTrackDetailModel_Empty_HasDefaultValues()
    {
        // Act
        var model = PlaylistTrackDetailModel.Empty;

        // Assert
        Assert.NotEqual(Guid.Empty, model.TrackId); // protože tam dáváš new Guid()
        Assert.Equal(string.Empty, model.TrackName);
        Assert.Equal(string.Empty, model.TrackArtist);
        Assert.Equal(string.Empty, model.TrackDescription);
        Assert.Equal(0, model.TrackDuration);
        Assert.Equal(Category.Others, model.TrackCategory);
        Assert.Equal(string.Empty, model.TrackUrl);
        Assert.Equal(string.Empty, model.TrackArtUrl);
    }

    [Fact]
    public void PlaylistTrackListModel_CanBeCreated()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.Now;

        // Act
        var model = new PlaylistTrackListModel
        {
            TrackId = id,
            TrackName = "Test List Song",
            TrackArtist = "List Artist",
            TrackDuration = 200,
            TrackCategory = Category.Rock,
            ArtUrl = "http://list.art.url",
            DateAdded = now
        };

        // Assert
        Assert.Equal(id, model.TrackId);
        Assert.Equal("Test List Song", model.TrackName);
        Assert.Equal("List Artist", model.TrackArtist);
        Assert.Equal(200, model.TrackDuration);
        Assert.Equal(Category.Rock, model.TrackCategory);
        Assert.Equal("http://list.art.url", model.ArtUrl);
        Assert.Equal(now, model.DateAdded);
    }

    [Fact]
    public void PlaylistTrackListModel_Empty_HasDefaultValues()
    {
        // Act
        var model = PlaylistTrackListModel.Empty;

        // Assert
        Assert.NotEqual(Guid.Empty, model.TrackId);
        Assert.Equal(string.Empty, model.TrackName);
        Assert.Equal(string.Empty, model.TrackArtist);
        Assert.Equal(0, model.TrackDuration);
        Assert.Equal(Category.Others, model.TrackCategory);
        Assert.Equal(string.Empty, model.ArtUrl);
    }
}
