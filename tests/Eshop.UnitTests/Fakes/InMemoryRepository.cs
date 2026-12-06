using System.Linq.Expressions;
using Eshop.Core.Domain;
using Eshop.Core.Infrastructure;

namespace Eshop.UnitTests.Fakes;

internal sealed class InMemoryRepository<TEntity> : IRepository<TEntity>
    where TEntity : class, IAggregateRoot
{
    public Dictionary<Guid, TEntity> Items { get; } = [];

    public InMemoryRepository(params TEntity[] seed)
    {
        foreach (var entity in seed)
        {
            Items[entity.Id] = entity;
        }
    }

    public Task<TEntity?> FindById(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(Items.GetValueOrDefault(id));

    public Task<IReadOnlyList<TEntity>> FindAll(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<TEntity>>([.. Items.Values]);

    public Task<bool> Any(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken) =>
        Task.FromResult(Items.Values.Any(predicate.Compile()));

    public Task Add(TEntity entity, CancellationToken cancellationToken)
    {
        Items.Add(entity.Id, entity);
        return Task.CompletedTask;
    }

    public Task Update(TEntity entity, CancellationToken cancellationToken)
    {
        Items[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task Remove(Guid id, CancellationToken cancellationToken)
    {
        Items.Remove(id);
        return Task.CompletedTask;
    }
}
