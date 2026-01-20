using System;
using TuneHub.BL.Mappers;
using TuneHub.BL.Models.Track;
using TuneHub.DAL.Entities;
using TuneHub.DAL.Enums;
using Xunit;

namespace TuneHub.BL.Tests.Mappers;

public class TrackModelMapperTests
{
    private readonly TrackModelMapper _mapper = new();

    [Fact]
    public void MapToListModel_FromEntity_ReturnsCorrectModel()
    {
        var entity = new TrackEntity
        {
            Id = Guid.NewGuid(),
            Name = "Test Track",
            Artist = "Test Artist",
            Duration = 3.5,
            Category = Category.Rock,
            ArtUrl = "https://example.com/art.jpg",
            Url = "https://example.com/track.mp3"
        };

        var model = _mapper.MapToListModel(entity);

        Assert.Equal(entity.Id, model.Id);
        Assert.Equal(entity.Name, model.Name);
        Assert.Equal(entity.Artist, model.Artist);
        Assert.Equal(entity.Duration, model.Duration);
        Assert.Equal(entity.Category, model.Category);
        Assert.Equal(entity.ArtUrl, model.ArtUrl);
    }

    [Fact]
    public void MapToDetailModel_FromEntity_ReturnsCorrectModel()
    {
        var entity = new TrackEntity
        {
            Id = Guid.NewGuid(),
            Name = "Detail Track",
            Artist = "Detail Artist",
            Description = "Some description",
            Duration = 4.2,
            Category = Category.Classical,
            Url = "https://example.com/track.mp3",
            ArtUrl = "https://example.com/art.jpg"
        };

        var model = _mapper.MapToDetailModel(entity);

        Assert.Equal(entity.Id, model.Id);
        Assert.Equal(entity.Name, model.Name);
        Assert.Equal(entity.Artist, model.Artist);
        Assert.Equal(entity.Description, model.Description);
        Assert.Equal(entity.Duration, model.Duration);
        Assert.Equal(entity.Category, model.Category);
        Assert.Equal(entity.Url, model.Url);
        Assert.Equal(entity.ArtUrl, model.ArtUrl);
    }

    [Fact]
    public void MapToEntity_FromDetailModel_ReturnsCorrectEntity()
    {
        var model = new TrackDetailModel
        {
            Id = Guid.NewGuid(),
            Name = "Entity Track",
            Artist = "Entity Artist",
            Description = "Entity description",
            Duration = 5.0,
            Category = Category.Jazz,
            Url = "https://example.com/entity.mp3",
            ArtUrl = "https://example.com/entity.jpg"
        };

        var entity = _mapper.MapToEntity(model);

        Assert.Equal(model.Id, entity.Id);
        Assert.Equal(model.Name, entity.Name);
        Assert.Equal(model.Artist, entity.Artist);
        Assert.Equal(model.Description, entity.Description);
        Assert.Equal(model.Duration, entity.Duration);
        Assert.Equal(model.Category, entity.Category);
        Assert.Equal(model.Url, entity.Url);
        Assert.Equal(model.ArtUrl, entity.ArtUrl);
    }
}

