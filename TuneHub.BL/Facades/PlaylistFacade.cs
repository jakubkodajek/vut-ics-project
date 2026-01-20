
using TuneHub.BL.Facades.Interfaces;
using TuneHub.BL.Mappers;
using TuneHub.BL.Models.Playlist;
using TuneHub.DAL.Entities;
using TuneHub.DAL.Mappers;
using TuneHub.DAL.UnitOfWork.Interfaces;

namespace TuneHub.BL.Facades;

public class PlaylistFacade(IUnitOfWorkFactory unitOfWorkFactory, PlaylistModelMapper modelMapper) : FacadeBase<PlaylistEntity, PlaylistListModel, PlaylistDetailModel,PlaylistEntityMapper>(unitOfWorkFactory, modelMapper), IPlaylistFacade
{
    protected override ICollection<string> IncludesNavigationPathDetail => [$"{nameof(PlaylistEntity.Tracks)}.{nameof(PlaylistTrackEntity.Track)}"];

    public async Task<IEnumerable<PlaylistListModel>> GetByNameAsync(string name)
    {
        return await GetAsyncQuery(
            filter: query => query.Where(t => t.Name.Contains(name))
        );
    }

    public async Task<IEnumerable<PlaylistListModel>> GetSortByNameAsync(bool descending = true)
    {
        return await GetAsyncQuery(
            orderBy: descending
                ? query => query.OrderByDescending(t => t.Name)
                : query => query.OrderBy(t => t.Name)
        );
    }


}
