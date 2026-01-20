
using TuneHub.BL.Models.Track;
using TuneHub.DAL.Entities;
using TuneHub.DAL.Enums;

namespace TuneHub.BL.Facades.Interfaces;

public interface ITrackFacade : IFacade<TrackEntity, TrackListModel, TrackDetailModel>
{
    Task<IEnumerable<TrackListModel>> GetByCategoryAsync(Category category);
    Task<IEnumerable<TrackListModel>> GetByNameAsync(string name);
    Task<IEnumerable<TrackListModel>> GetByArtistAsync(string artistName);
    Task<IEnumerable<TrackListModel>> GetSortByNameAsync(bool descending = true);

}
