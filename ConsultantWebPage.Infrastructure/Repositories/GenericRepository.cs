using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

public abstract class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : Entity
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    protected GenericRepository(ApplicationDbContext context)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));

        _dbSet = _context.Set<TEntity>();
    }

    public virtual async Task<Result<TEntity>> GetByIdAsync(
        int id)
    {
        if (id <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da entidade é inválido."
            );
        }

        TEntity? entity = await _dbSet.FindAsync(id);

        if (entity is null)
        {
            return Error.NotFound(
                ErrorCodes.Common.NotFound,
                $"{typeof(TEntity).Name} com ID {id} não encontrado."
            );
        }

        return Result<TEntity>.Success(entity);
    }


    public virtual async Task<Result<IEnumerable<TEntity>>>
        GetAllAsync()
    {
        List<TEntity> items = await _dbSet
            .AsNoTracking()
            .ToListAsync();

        return Result<IEnumerable<TEntity>>.Success(items);
    }

    public virtual async Task<Result> AddAsync(
        TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await _dbSet.AddAsync(entity);

        return Result.Success();
    }

    public virtual Task<Result> UpdateAsync(
        TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (_context.Entry(entity).State == EntityState.Detached)
        {
            _dbSet.Update(entity);
        }

        return Task.FromResult(Result.Success());
    }

    public virtual Task<Result> RemoveAsync(
        TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _dbSet.Remove(entity);

        return Task.FromResult(Result.Success());
    }

    public virtual async Task<bool> ExistsAsync(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        return await _dbSet.AnyAsync(
            entity => entity.Id == id);
    }
}
