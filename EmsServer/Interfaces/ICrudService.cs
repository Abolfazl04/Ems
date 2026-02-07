using EmsServer.Models;

namespace EmsServer.Interfaces;

public interface ICrudService<TEntity>
{
    public Task<IEnumerable<TEntity>> GetAllAsync(BaseQuery? query);
    public Task<IEnumerable<TEntity>>? GetByQuery(IQueryable<TEntity> query);
    public Task DeleteByQuery(IQueryable<TEntity> query);
    public Task<TEntity?> GetByIdAsync(int id);
    public Task<TEntity?> CreateAsync(TEntity entity);
    public Task<TEntity?> CreateRangeAsync(List<TEntity> entities);
    public Task<TEntity?> UpdateAsync(int id, TEntity entity);
    public Task DeleteAsync(int id);
    public IQueryable<TEntity> CreateBaseQuery();
    public Task<int> GetCount(IQueryable<TEntity>? query);

}
