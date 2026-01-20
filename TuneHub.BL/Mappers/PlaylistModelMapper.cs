
using TuneHub.BL.Models.Playlist;
using TuneHub.DAL.Entities;

namespace TuneHub.BL.Mappers;

public class PlaylistModelMapper(PlaylistTrackModelMapper playlistTrackModelMapper)
    : ModelMapperBase<PlaylistEntity, PlaylistListModel, PlaylistDetailModel>
{
    public override PlaylistListModel MapToListModel(PlaylistEntity? entity)
    {
        return entity is null
            ? PlaylistListModel.Empty
            : new() { Id = entity.Id, Name = entity.Name, ArtUrl = entity.ArtUrl };
    }

    public override PlaylistDetailModel MapToDetailModel(PlaylistEntity? entity)
    {
        return entity is null
            ? PlaylistDetailModel.Empty
            : new()
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                ArtUrl = entity.ArtUrl,
                Tracks = playlistTrackModelMapper.MapToListModel(entity.Tracks).ToObservableCollection()
            };
    }

    public override PlaylistEntity MapToEntity(PlaylistDetailModel model)
    {
        return new()
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            ArtUrl = model.ArtUrl,
        };
    }
}
