
using TuneHub.BL.Models.Interfaces;
using TuneHub.DAL.Entities;

namespace TuneHub.BL.Facades.Interfaces;

public interface IFacade<TEntity, TListModel, TDetailModel>
    where TEntity : class, IEntity
    where TListModel : IModel
    where TDetailModel : class, IModel
{
    Task DeleteAsync(Guid id);
    Task<TDetailModel?> GetByIdAsync(Guid id);
    Task<IEnumerable<TListModel>> GetAll();

    Task<IEnumerable<TListModel>> GetAsyncQuery(
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null);
    Task<TDetailModel> SaveAsync(TDetailModel model);
}
