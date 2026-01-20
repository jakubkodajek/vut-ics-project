
using TuneHub.BL.Facades.Interfaces;
using TuneHub.BL.Mappers;
using TuneHub.BL.Models.Track;
using TuneHub.DAL.Entities;
using TuneHub.DAL.Enums;
using TuneHub.DAL.Mappers;
using TuneHub.DAL.UnitOfWork.Interfaces;

namespace TuneHub.BL.Facades;

public class TrackFacade(IUnitOfWorkFactory unitOfWorkFactory, TrackModelMapper modelMapper)
    : FacadeBase<TrackEntity, TrackListModel, TrackDetailModel, TrackEntityMapper>(unitOfWorkFactory, modelMapper),
        ITrackFacade
{

    public async Task<IEnumerable<TrackListModel>> GetByCategoryAsync(Category category)
    {
        return await GetAsyncQuery(
            filter: query => query.Where(t => t.Category == category)
        );
    }

    public async Task<IEnumerable<TrackListModel>> GetByNameAsync(string name)
    {
        return await GetAsyncQuery(
            filter: query => query.Where(t => t.Name.Contains(name))
        );
    }

    public async Task<IEnumerable<TrackListModel>> GetByArtistAsync(string artistName)
    {
        return await GetAsyncQuery(
            filter: query => query.Where(t => t.Artist == artistName)
        );
    }

    public async Task<IEnumerable<TrackListModel>> GetSortByNameAsync(bool descending = true)
    {
        return await GetAsyncQuery(
            orderBy: descending
                ? query => query.OrderByDescending(t => t.Name)
                : query => query.OrderBy(t => t.Name)
        );
    }
}
