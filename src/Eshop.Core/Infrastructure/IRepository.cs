using System.Linq.Expressions;
using Eshop.Core.Domain;

namespace Eshop.Core.Infrastructure;

public interface IRepository<TEntity>
    where TEntity : class, IAggregateRoot
{
    Task<TEntity?> FindById(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<TEntity>> FindAll(CancellationToken cancellationToken);
    Task<bool> Any(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);
    Task Add(TEntity entity, CancellationToken cancellationToken);
    Task Update(TEntity entity, CancellationToken cancellationToken);
    Task Remove(Guid id, CancellationToken cancellationToken);
}
