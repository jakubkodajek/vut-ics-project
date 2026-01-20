using System;
using TuneHub.BL.Mappers;
using TuneHub.BL.Models.PlaylistTrack;
using TuneHub.DAL.Entities;
using Xunit;

namespace TuneHub.BL.Tests.Mappers;

public class PlaylistTrackModelMapperTests
{
    private readonly PlaylistTrackModelMapper _mapper = new();

    private static PlaylistTrackEntity GetSampleEntity()
        => new()
        {
            Id = Guid.NewGuid(),
            DateAdded = DateTime.UtcNow,
            PlaylistId = Guid.NewGuid(),
            TrackId = Guid.NewGuid(),
            Playlist = new PlaylistEntity
            {
                Id = Guid.NewGuid(),
                Name = "Test Playlist",
                Description = "Test Desc",
                ArtUrl = "https://example.com/art.jpg"
            },
            Track = new TrackEntity
            {
                Id = Guid.NewGuid(),
                Name = "Sample",
                Artist = "Artist",
                Description = "Desc",
                Duration = 3.2,
                Category = DAL.Enums.Category.Pop,
                Url = "https://track.mp3",
                ArtUrl = "https://track.jpg"
            }
        };

    [Fact]
    public void MapToListModel_FromEntity_ReturnsCorrectModel()
    {
        var entity = GetSampleEntity();

        var model = _mapper.MapToListModel(entity);

        Assert.Equal(entity.Id, model.Id);
        Assert.Equal(entity.Track.Name, model.TrackName);
        Assert.Equal(entity.Track.Artist, model.TrackArtist);
        Assert.Equal(entity.Track.Duration, model.TrackDuration);
        Assert.Equal(entity.Track.Category, model.TrackCategory);
        Assert.Equal(entity.Track.ArtUrl, model.ArtUrl);
        Assert.Equal(entity.DateAdded, model.DateAdded);
    }

    [Fact]
    public void MapToDetailModel_FromEntity_ReturnsCorrectModel()
    {
        var entity = GetSampleEntity();

        var model = _mapper.MapToDetailModel(entity);

        Assert.Equal(entity.Id, model.Id);
        Assert.Equal(entity.Track.Description, model.TrackDescription);
        Assert.Equal(entity.Track.Url, model.TrackUrl);
        Assert.Equal(entity.Track.ArtUrl, model.TrackArtUrl);
    }

    [Fact]
    public void MapToEntity_FromDetailModelAndPlaylistId_ReturnsCorrectEntity()
    {
        var detail = new PlaylistTrackDetailModel
        {
            Id = Guid.NewGuid(),
            TrackId = Guid.NewGuid(),
            TrackName = "Sample Track",
            TrackArtist = "Artist",
            TrackDescription = "Desc",
            TrackDuration = 2.5,
            TrackCategory = DAL.Enums.Category.Rock,
            TrackUrl = "https://example.com/track.mp3",
            TrackArtUrl = "https://example.com/art.jpg",
            DateAdded = DateTime.UtcNow
        };
        var playlistId = Guid.NewGuid();

        var entity = _mapper.MapToEntity(detail, playlistId);

        Assert.Equal(detail.TrackId, entity.TrackId);
        Assert.Equal(playlistId, entity.PlaylistId);
        Assert.Equal(detail.DateAdded, entity.DateAdded);
    }

    [Fact]
    public void MapToEntity_FromListModelAndPlaylistId_ReturnsCorrectEntity()
    {
        var list = new PlaylistTrackListModel
        {
            Id = Guid.NewGuid(),
            TrackId = Guid.NewGuid(),
            TrackName = "List Track",
            TrackArtist = "Artist",
            TrackDuration = 3.0,
            TrackCategory = DAL.Enums.Category.HipHop,
            ArtUrl = "https://example.com/art.jpg",
            DateAdded = DateTime.UtcNow
        };

        var playlistId = Guid.NewGuid();

        var entity = _mapper.MapToEntity(list, playlistId);

        Assert.Equal(list.TrackId, entity.TrackId);
        Assert.Equal(playlistId, entity.PlaylistId);
    }

    [Fact]
    public void MapToListModel_FromDetailModel_ReturnsCorrectListModel()
    {
        var detail = new PlaylistTrackDetailModel
        {
            Id = Guid.NewGuid(),
            TrackId = Guid.NewGuid(),
            TrackName = "Track",
            TrackArtist = "Artist",
            TrackDescription = "Some description",
            TrackDuration = 2.5,
            TrackCategory = DAL.Enums.Category.Rock,
            TrackUrl = "https://example.com/track.mp3",
            TrackArtUrl = "https://art.jpg",
            DateAdded = DateTime.UtcNow
        };

        var list = _mapper.MapToListModel(detail);

        Assert.Equal(detail.Id, list.Id);
        Assert.Equal(detail.TrackName, list.TrackName);
    }

    [Fact]
    public void MapToExistingDetailModel_UpdatesModelCorrectly()
    {
        var list = new PlaylistTrackListModel
        {
            Id = Guid.NewGuid(),
            TrackId = Guid.NewGuid(),
            TrackName = "Updated",
            TrackArtist = "New Artist",
            TrackDuration = 4.5,
            TrackCategory = DAL.Enums.Category.HipHop,
            ArtUrl = "https://art-updated.jpg",
            DateAdded = DateTime.UtcNow
        };

        var existing = new PlaylistTrackDetailModel
        {
            Id = list.Id,
            TrackId = list.TrackId,
            TrackName = "Old",
            TrackArtist = "Old",
            TrackDescription = "Old Desc",
            TrackDuration = 2.0,
            TrackCategory = DAL.Enums.Category.Classical,
            TrackUrl = "https://old-url.com",
            TrackArtUrl = "https://old-art.com",
            DateAdded = list.DateAdded
        };

        _mapper.MapToExistingDetailModel(existing, list);

        Assert.Equal(list.TrackName, existing.TrackName);
        Assert.Equal(list.TrackArtist, existing.TrackArtist);
        Assert.Equal(list.TrackDuration, existing.TrackDuration);
        Assert.Equal(list.TrackCategory, existing.TrackCategory);
        Assert.Equal(list.ArtUrl, existing.TrackArtUrl);
    }
}
