using System.Linq.Expressions;
using Eshop.Core.Infrastructure;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace Eshop.UnitTests.Fakes;

/// <summary>
/// In-memory order store that keeps BSON snapshots instead of references, like a real database:
/// changes made to a loaded aggregate are lost unless <see cref="Update"/> succeeds.
/// Needs the Order class map registered (<c>AddOrderInfrastructure()</c>).
/// </summary>
internal sealed class SnapshotOrderRepository : IRepository<Order.Domain.Order>
{
    private readonly Dictionary<Guid, BsonDocument> _documents = [];

    /// <summary>When set, <see cref="Update"/> throws, simulating a database outage.</summary>
    public bool FailUpdates { get; set; }

    public Order.Domain.Order? Get(Guid id) => _documents.TryGetValue(id, out var document) ? Load(document) : null;

    public Task<Order.Domain.Order?> FindById(Guid id, CancellationToken cancellationToken) => Task.FromResult(Get(id));

    public Task<IReadOnlyList<Order.Domain.Order>> FindAll(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Order.Domain.Order>>([.. _documents.Values.Select(Load)]);

    public Task<bool> Any(Expression<Func<Order.Domain.Order, bool>> predicate, CancellationToken cancellationToken) =>
        Task.FromResult(_documents.Values.Select(Load).Any(predicate.Compile()));

    public Task Add(Order.Domain.Order entity, CancellationToken cancellationToken)
    {
        _documents.Add(entity.Id, entity.ToBsonDocument());
        return Task.CompletedTask;
    }

    /// <summary>Makes the next <paramref name="count"/> updates fail (slowly, so other calls queue up behind them).</summary>
    public void FailNextUpdates(int count) => _failNext = count;

    private int _failNext;

    public async Task Update(Order.Domain.Order entity, CancellationToken cancellationToken)
    {
        if (FailUpdates || _failNext > 0)
        {
            if (_failNext > 0)
            {
                _failNext--;
            }

            await Task.Delay(50, cancellationToken);
            throw new InvalidOperationException("Simulated database failure.");
        }

        _documents[entity.Id] = entity.ToBsonDocument();
    }

    public Task Remove(Guid id, CancellationToken cancellationToken)
    {
        _documents.Remove(id);
        return Task.CompletedTask;
    }

    private static Order.Domain.Order Load(BsonDocument document) => BsonSerializer.Deserialize<Order.Domain.Order>(document);
}
