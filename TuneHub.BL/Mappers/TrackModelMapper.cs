
using TuneHub.BL.Models.Track;
using TuneHub.DAL.Entities;

namespace TuneHub.BL.Mappers;

public class TrackModelMapper : ModelMapperBase<TrackEntity, TrackListModel, TrackDetailModel>
{
    public override TrackListModel MapToListModel(TrackEntity? entity)
    {
        return entity is null ? TrackListModel.Empty : new TrackListModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Artist = entity.Artist,
            Duration = entity.Duration,
            Category = entity.Category,
            ArtUrl = entity.ArtUrl
        };
    }

    public override TrackDetailModel MapToDetailModel(TrackEntity? entity)
    {
        return entity is null
            ? TrackDetailModel.Empty
            : new TrackDetailModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Artist = entity.Artist,
                Description = entity.Description,
                Duration = entity.Duration,
                Category = entity.Category,
                Url = entity.Url,
                ArtUrl = entity.ArtUrl
            };
    }

    public override TrackEntity MapToEntity(TrackDetailModel model)
    {
        return new TrackEntity()
        {
            Id = model.Id,
            Name = model.Name,
            Artist = model.Artist,
            Description = model.Description,
            Duration = model.Duration,
            Category = model.Category,
            Url = model.Url,
            ArtUrl = model.ArtUrl
        };
    }
}

