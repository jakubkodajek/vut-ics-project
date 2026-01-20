using Microsoft.EntityFrameworkCore;
using TuneHub.BL.Facades.Interfaces;
using TuneHub.BL.Mappers;
using TuneHub.BL.Models.PlaylistTrack;
using TuneHub.DAL.Entities;
using TuneHub.DAL.Enums;
using TuneHub.DAL.Mappers;
using TuneHub.DAL.Repositories.Interfaces;
using TuneHub.DAL.UnitOfWork.Interfaces;

namespace TuneHub.BL.Facades;

public class PlaylistTrackFacade(
    IUnitOfWorkFactory unitOfWorkFactory,
    PlaylistTrackModelMapper playlistTrackModelMapper
) : FacadeBase<PlaylistTrackEntity, PlaylistTrackListModel, PlaylistTrackDetailModel, PlaylistTrackEntityMapper>(
        unitOfWorkFactory,
        playlistTrackModelMapper
    ), IPlaylistTrackFacade
{
    public async Task SaveAsync(PlaylistTrackDetailModel model, Guid playlistId)
    {
        var entity = playlistTrackModelMapper.MapToEntity(model, playlistId);

        await using var uow = unitOfWorkFactory.Create();
        var repo = uow.GetRepository<PlaylistTrackEntity, PlaylistTrackEntityMapper>();

        if (await repo.ExistsAsync(entity))
        {
            await repo.UpdateAsync(entity);
            await uow.CommitAsync();
        }
    }

    public async Task SaveAsync(PlaylistTrackListModel model, Guid playlistId)
    {
        var entity = playlistTrackModelMapper.MapToEntity(model, playlistId);

        await using var uow = unitOfWorkFactory.Create();
        var repo = uow.GetRepository<PlaylistTrackEntity, PlaylistTrackEntityMapper>();

        repo.Insert(entity);
        await uow.CommitAsync();
    }

    public async Task<IEnumerable<PlaylistTrackListModel>> GetByNameAsync(string name, Guid playlistId)
    {
        return await GetAsyncQuery(
            filter: q => q.Where(t =>
                t.PlaylistId == playlistId &&
                t.Track.Name.Contains(name)
            )
        );
    }

    public async Task<IEnumerable<PlaylistTrackListModel>> GetByCategoryAsync(Category category, Guid playlistId)
    {
        return await GetAsyncQuery(
            filter: q => q.Where(t =>
                t.PlaylistId == playlistId &&
                t.Track.Category == category
            )
        );
    }

    public async Task<IEnumerable<PlaylistTrackListModel>> GetSortByNameAsync(Guid playlistId,bool descending)
    {
        return await GetAsyncQuery(
            filter: q => q.Where(t => t.PlaylistId == playlistId),
            orderBy: descending
                ? q => q.OrderByDescending(t => t.Track.Name)
                : q => q.OrderBy(t => t.Track.Name)
        );
    }

    public async Task<IEnumerable<PlaylistTrackListModel>> GetSortByDateAddedAsync(Guid playlistId,bool descending)
    {
        return await GetAsyncQuery(
            filter: q => q.Where(t => t.PlaylistId == playlistId),
            orderBy: descending
                ? q => q.OrderByDescending(t => t.DateAdded)
                : q => q.OrderBy(t => t.DateAdded)
        );
    }

    public async Task<IEnumerable<PlaylistTrackListModel>> GetByPlaylistIdAsync(Guid playlistId)
    {
        return await GetAsyncQuery(
            filter: q => q.Where(t => t.PlaylistId == playlistId)
        );
    }

    public async Task DeleteByTrackIdAsync(Guid trackId)
    {
        await using var uow = unitOfWorkFactory.Create();
        var repo = uow.GetRepository<PlaylistTrackEntity, PlaylistTrackEntityMapper>();

        var itemsToDelete = await repo
            .Get()
            .Where(pt => pt.TrackId == trackId)
            .ToListAsync();

        foreach (var item in itemsToDelete)
        {
            await repo.DeleteAsync(item.Id);
        }

        await uow.CommitAsync();
    }

    public async Task DeleteTrackFromPlaylistAsync(Guid playlistId, Guid trackId)
    {
        await using var uow = unitOfWorkFactory.Create();
        var repo = uow.GetRepository<PlaylistTrackEntity, PlaylistTrackEntityMapper>();

        var entity = await repo
            .Get()
            .SingleOrDefaultAsync(pt => pt.PlaylistId == playlistId && pt.TrackId == trackId);

        if (entity != null)
        {
            await repo.DeleteAsync(entity.Id);
            await uow.CommitAsync();
        }
    }

    public async Task<bool> ExistsInPlaylistAsync(Guid playlistId, Guid trackId)
    {
        await using var uow = unitOfWorkFactory.Create();
        var repo = uow.GetRepository<PlaylistTrackEntity, PlaylistTrackEntityMapper>();

        return await repo
            .Get()
            .AnyAsync(pt => pt.PlaylistId == playlistId && pt.TrackId == trackId);
    }


}
