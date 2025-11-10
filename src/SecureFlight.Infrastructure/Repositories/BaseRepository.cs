using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SecureFlight.Core.Interfaces;

namespace SecureFlight.Infrastructure.Repositories;

public class BaseRepository<TEntity>(SecureFlightDbContext context)
    : IRepository<TEntity>
    where TEntity : class
{
    public async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        return await context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<IReadOnlyList<TEntity>> FilterAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await context.Set<TEntity>().AsNoTracking().Where(predicate).ToListAsync();
    }

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        var entry = context.Entry(entity);
        entry.State = EntityState.Modified;
        await SaveChangesAsync();
        return entity;
    }

    public async Task<TEntity> GetByIdAsync(params object[] keyValues)
    {
        return await context.Set<TEntity>().FindAsync(keyValues);
    }

    public async Task<int> SaveChangesAsync() => await context.SaveChangesAsync();

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        var entry = context.Set<TEntity>().AddAsync(entity).ConfigureAwait(false);
        await SaveChangesAsync();
        return entity;
    }
}