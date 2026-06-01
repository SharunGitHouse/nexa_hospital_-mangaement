using System.Linq.Expressions;
using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace HMS.Infrastructure.Persistence;

public sealed class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : AuditableEntity
{
    private readonly HospitalDbContext _dbContext;

    public GenericRepository(HospitalDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<TEntity>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbContext.Set<TEntity>();
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<TEntity>> GetPagedAsync(QueryParameters queryParameters, Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbContext.Set<TEntity>();
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        if (!string.IsNullOrWhiteSpace(queryParameters.SortBy))
        {
            query = queryParameters.SortDescending
                ? query.OrderByDescending(e => EF.Property<object>(e, queryParameters.SortBy))
                : query.OrderBy(e => EF.Property<object>(e, queryParameters.SortBy));
        }
        else
        {
            query = query.OrderByDescending(x => x.CreatedAt);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return new PagedResult<TEntity>(items, queryParameters.PageNumber, queryParameters.PageSize, totalCount);
    }

    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<TEntity>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(TEntity entity)
    {
        _dbContext.Set<TEntity>().Update(entity);
    }

    public void Delete(TEntity entity)
    {
        _dbContext.Set<TEntity>().Remove(entity);
    }
}
