
using TuneHub.BL.Models.Playlist;
using TuneHub.DAL.Entities;

namespace TuneHub.BL.Facades.Interfaces;

public interface IPlaylistFacade : IFacade<PlaylistEntity, PlaylistListModel, PlaylistDetailModel>
{
    Task<IEnumerable<PlaylistListModel>> GetByNameAsync(string name);
    Task<IEnumerable<PlaylistListModel>> GetSortByNameAsync(bool descending = true);
}
