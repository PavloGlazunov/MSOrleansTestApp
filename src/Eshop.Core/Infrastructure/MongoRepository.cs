using System.Linq.Expressions;
using Eshop.Core.Domain;
using MongoDB.Driver;

namespace Eshop.Core.Infrastructure;

public class MongoRepository<TEntity>(IMongoDatabase database) : IRepository<TEntity>
    where TEntity : class, IAggregateRoot
{
    private readonly IMongoCollection<TEntity> _entities =
        database.GetCollection<TEntity>($"{typeof(TEntity).Name}Collection");

    public async Task<TEntity?> FindById(Guid id, CancellationToken cancellationToken) =>
        await _entities.Find(entity => entity.Id == id).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<TEntity>> FindAll(CancellationToken cancellationToken) =>
        await _entities.Find(FilterDefinition<TEntity>.Empty).ToListAsync(cancellationToken);

    public Task<bool> Any(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken) =>
        _entities.Find(predicate).AnyAsync(cancellationToken);

    public Task Add(TEntity entity, CancellationToken cancellationToken) =>
        _entities.InsertOneAsync(entity, cancellationToken: cancellationToken);

    public Task Update(TEntity entity, CancellationToken cancellationToken) =>
        _entities.ReplaceOneAsync(e => e.Id == entity.Id, entity, cancellationToken: cancellationToken);

    public Task Remove(Guid id, CancellationToken cancellationToken) =>
        _entities.DeleteOneAsync(entity => entity.Id == id, cancellationToken);
}
