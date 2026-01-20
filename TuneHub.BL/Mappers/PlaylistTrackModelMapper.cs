
using TuneHub.BL.Models.PlaylistTrack;
using TuneHub.DAL.Entities;

namespace TuneHub.BL.Mappers;

public class PlaylistTrackModelMapper : ModelMapperBase<PlaylistTrackEntity, PlaylistTrackListModel, PlaylistTrackDetailModel>
{
    public override PlaylistTrackListModel MapToListModel(PlaylistTrackEntity? entity)
    {
        return entity is null ? PlaylistTrackListModel.Empty : new PlaylistTrackListModel
        {
            Id = entity.Id,
            TrackId = entity.Track.Id,
            TrackName = entity.Track.Name,
            TrackArtist = entity.Track.Artist,
            TrackDuration = entity.Track.Duration,
            TrackCategory = entity.Track.Category,
            ArtUrl = entity.Track.ArtUrl,
            DateAdded = entity.DateAdded
        };
    }

    public override PlaylistTrackDetailModel MapToDetailModel(PlaylistTrackEntity? entity)
    {
        return entity is null
            ? PlaylistTrackDetailModel.Empty
            : new PlaylistTrackDetailModel
            {
                Id = entity.Id,
                TrackId = entity.Track.Id,
                TrackName = entity.Track.Name,
                TrackArtist = entity.Track.Artist,
                TrackDescription = entity.Track.Description,
                TrackDuration = entity.Track.Duration,
                TrackCategory = entity.Track.Category,
                TrackUrl = entity.Track.Url,
                TrackArtUrl = entity.Track.ArtUrl,
                DateAdded = entity.DateAdded
            };
    }

    public PlaylistTrackListModel MapToListModel(PlaylistTrackDetailModel detailModel)
    {
        return new()
        {
            Id = detailModel.Id,
            TrackId = detailModel.TrackId,
            TrackName = detailModel.TrackName,
            TrackArtist = detailModel.TrackArtist,
            TrackDuration = detailModel.TrackDuration,
            TrackCategory = detailModel.TrackCategory,
            ArtUrl = detailModel.TrackArtUrl,
            DateAdded = detailModel.DateAdded
        };
    }

    public void MapToExistingDetailModel(PlaylistTrackDetailModel existingDetailModel,
        PlaylistTrackListModel detailModel)
    {
        existingDetailModel.TrackId = detailModel.TrackId;
        existingDetailModel.TrackName = detailModel.TrackName;
        existingDetailModel.TrackArtist = detailModel.TrackArtist;
        existingDetailModel.TrackDuration = detailModel.TrackDuration;
        existingDetailModel.TrackCategory = detailModel.TrackCategory;
        existingDetailModel.TrackArtUrl = detailModel.ArtUrl;

    }

    public override PlaylistTrackEntity MapToEntity(PlaylistTrackDetailModel model)
    {
        throw new NotImplementedException("Not Supported. use other MapToEntity instead");
    }

    public PlaylistTrackEntity MapToEntity(PlaylistTrackDetailModel model, Guid playlistId)
    {
        return new()
        {
            Id = model.Id,
            PlaylistId = playlistId,
            TrackId = model.TrackId,
            DateAdded = model.DateAdded,
            Playlist = null!,
            Track = null!
        };
    }

    public PlaylistTrackEntity MapToEntity(PlaylistTrackListModel model, Guid playlistId)
    {
        return new()
        {
            Id = model.Id,
            PlaylistId = playlistId,
            TrackId = model.TrackId,
            DateAdded = model.DateAdded,
            Playlist = null!,
            Track = null!
        };
    }
}
