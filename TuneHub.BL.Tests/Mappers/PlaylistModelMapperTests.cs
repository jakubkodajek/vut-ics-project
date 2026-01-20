using System;
using System.Collections.Generic;
using TuneHub.BL.Mappers;
using TuneHub.BL.Models.Playlist;
using TuneHub.BL.Models.PlaylistTrack;
using TuneHub.DAL.Entities;
using Xunit;

namespace TuneHub.BL.Tests.Mappers;

public class PlaylistModelMapperTests
{
    private readonly PlaylistModelMapper _mapper;

    public PlaylistModelMapperTests()
    {
        var playlistTrackMapper = new PlaylistTrackModelMapper();
        _mapper = new PlaylistModelMapper(playlistTrackMapper);
    }

    [Fact]
    public void MapToListModel_FromEntity_ReturnsCorrectListModel()
    {
        var entity = new PlaylistEntity
        {
            Id = Guid.NewGuid(),
            Name = "Test Playlist",
            ArtUrl = "https://example.com/art.jpg"
        };

        var model = _mapper.MapToListModel(entity);

        Assert.Equal(entity.Id, model.Id);
        Assert.Equal(entity.Name, model.Name);
        Assert.Equal(entity.ArtUrl, model.ArtUrl);
    }

    [Fact]
    public void MapToDetailModel_FromEntity_ReturnsCorrectDetailModel()
    {
        var track = new TrackEntity
        {
            Id = Guid.NewGuid(),
            Name = "Track 1",
            Artist = "Artist 1",
            Description = "Test Desc",
            Duration = 3.5,
            Category = DAL.Enums.Category.Pop,
            Url = "https://example.com/track.mp3",
            ArtUrl = "https://example.com/art.jpg"
        };

        var playlist = new PlaylistEntity
        {
            Id = Guid.NewGuid(),
            Name = "Test Playlist",
            Description = "Test Desc",
            ArtUrl = "https://example.com/playlist.jpg"
        };

        var playlistTrack = new PlaylistTrackEntity
        {
            Id = Guid.NewGuid(),
            Track = track,
            TrackId = track.Id,
            PlaylistId = Guid.NewGuid(),
            Playlist = playlist,
            DateAdded = DateTime.UtcNow
        };

        var entity = new PlaylistEntity
        {
            Id = Guid.NewGuid(),
            Name = "Test Playlist",
            Description = "Desc",
            ArtUrl = "https://example.com/art.jpg",
            Tracks = new List<PlaylistTrackEntity> { playlistTrack }
        };

        var model = _mapper.MapToDetailModel(entity);

        Assert.Equal(entity.Id, model.Id);
        Assert.Equal(entity.Description, model.Description);
        Assert.Single(model.Tracks);
        Assert.Equal(track.Name, model.Tracks[0].TrackName);
    }

    [Fact]
    public void MapToEntity_FromDetailModel_ReturnsCorrectEntity()
    {
        var model = new PlaylistDetailModel
        {
            Id = Guid.NewGuid(),
            Name = "Test Playlist",
            Description = "Desc",
            ArtUrl = "https://example.com/art.jpg"
        };

        var entity = _mapper.MapToEntity(model);

        Assert.Equal(model.Id, entity.Id);
        Assert.Equal(model.Name, entity.Name);
        Assert.Equal(model.Description, entity.Description);
        Assert.Equal(model.ArtUrl, entity.ArtUrl);
    }
}

