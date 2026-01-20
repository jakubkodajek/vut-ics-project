using TuneHub.BL.Models.PlaylistTrack;
using TuneHub.DAL.Enums;

namespace TuneHub.BL.Facades.Interfaces;

public interface IPlaylistTrackFacade
{
    Task SaveAsync(PlaylistTrackDetailModel model, Guid playlistId);
    Task SaveAsync(PlaylistTrackListModel model, Guid playlistId);
    Task DeleteAsync(Guid playlistId);
    Task DeleteByTrackIdAsync(Guid trackId);
    Task DeleteTrackFromPlaylistAsync(Guid playlistId, Guid trackId);
    Task<bool> ExistsInPlaylistAsync(Guid playlistId, Guid trackId);


    Task<IEnumerable<PlaylistTrackListModel>> GetByNameAsync(string name, Guid playlistId);
    Task<IEnumerable<PlaylistTrackListModel>> GetByCategoryAsync(Category category, Guid playlistId);
    Task<IEnumerable<PlaylistTrackListModel>> GetSortByNameAsync(Guid playlistId,bool descending = true);
    Task<IEnumerable<PlaylistTrackListModel>> GetSortByDateAddedAsync(Guid playlistId, bool descending = true);
    Task<IEnumerable<PlaylistTrackListModel>> GetByPlaylistIdAsync(Guid playlistId);
}
