using EmsServer.Data;
using EmsServer.Interfaces;
using EmsServer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Linq;

namespace EmsServer.Services
{
    public class CrudService<TEntity> : ICrudService<TEntity> where TEntity : class
    {
        private readonly AppDbContext db;
        private readonly DbSet<TEntity> dbSet;

        public CrudService(AppDbContext appDbContext)
        {
            DateTime s = new();
            db = appDbContext;
            dbSet = db.Set<TEntity>();
            var z = db.Logs.Where(x => x.Timestamp == s);

        }

        public async Task<TEntity> CreateAsync(TEntity entity)
        {
            await dbSet.AddAsync(entity);
            await db.SaveChangesAsync();
            return entity;
        }

        public IQueryable<TEntity> CreateBaseQuery()
        {
            IQueryable<TEntity> QueryBase = dbSet.AsQueryable();
            return QueryBase;
        }

        public async Task<TEntity?> CreateRangeAsync(List<TEntity> entities)
        {
            await dbSet.AddRangeAsync(entities);
            await db.SaveChangesAsync();
            return entities[0];
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await dbSet.FindAsync(id);
            if (entity is null)
            {
                return;
            }
            dbSet.Remove(entity);
            await db.SaveChangesAsync();
        }

        public async Task DeleteByQuery(IQueryable<TEntity> query)
        {
            if (query is null || query.Count() == 0)
            {
                return;
            }
            dbSet.RemoveRange(query);
            await db.SaveChangesAsync();
        }

    

        public async Task<IEnumerable<TEntity>> GetAllAsync(BaseQuery? query)
        {
            if (query is null)
            {
                return await dbSet.ToListAsync();
            }
            int Take = query.Take ?? await dbSet.CountAsync();
            return await dbSet
                        .Skip(query.Skip ?? 0)
                        .Take(Take)
                        .ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<TEntity>>? GetByQuery(IQueryable<TEntity> query)
        {
            if (query is null || query.Count() == 0)
            {
                return null;
            }
            return await query.ToListAsync();
        }

        public Task<int> GetCount(IQueryable<TEntity>? query)
        {
            if(query is null)
            {
                return dbSet.CountAsync();
            }
            return query.CountAsync();
        }

        public async Task<TEntity?> UpdateAsync(int id, TEntity UpdatedEntity)
        {
            var existing = await GetByIdAsync(id);
            if (existing is null)
            {
                return null;
            }
            dbSet.Entry(existing).CurrentValues.SetValues(UpdatedEntity);
            //dbSet.Update(UpdatedEntity);
            await db.SaveChangesAsync();
            return UpdatedEntity;
        }
    }
}
