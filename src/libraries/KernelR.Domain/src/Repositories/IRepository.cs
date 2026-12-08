using KernelR.Domain.Abstractions;
using System.Linq.Expressions;

namespace KernelR.Domain.Repositories;

/// <summary>
/// Defines a generic repository for accessing and managing entities.
/// </summary>
/// <typeparam name="TId">The type of the entity identifier.</typeparam>
/// <typeparam name="TEntity">The type of entity managed by the repository.</typeparam>
public interface IRepository<TId, TEntity>
    where TId : struct
    where TEntity : class, IEntity<TId>
{
    /// <summary>
    /// Retrieves an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to retrieve.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// The entity if found; otherwise, <see langword="null"/>.
    /// </returns>
    Task<TEntity?> GetByIdAsync(
        TId id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the first entity that matches the specified predicate.
    /// </summary>
    /// <param name="predicate">The condition used to match entities.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// The first matching entity if found; otherwise, <see langword="null"/>.
    /// </returns>
    Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all entities.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A read-only list of entities.</returns>
    Task<IReadOnlyList<TEntity>> ListAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all entities that match the specified predicate.
    /// </summary>
    /// <param name="predicate">The condition used to filter entities.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A read-only list of matching entities.</returns>
    Task<IReadOnlyList<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether any entity matches the specified predicate.
    /// </summary>
    /// <param name="predicate">The condition used to match entities.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// <see langword="true"/> if at least one matching entity exists;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether an entity with the specified identifier exists.
    /// </summary>
    /// <param name="id">The identifier of the entity to check.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// <see langword="true"/> if the entity exists; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    Task<bool> ExistsAsync(
        TId id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts all entities.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The total number of entities.</returns>
    Task<int> CountAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts the entities that match the specified predicate.
    /// </summary>
    /// <param name="predicate">The condition used to filter entities.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The number of matching entities.</returns>
    Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new entity to the repository.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds multiple entities to the repository.
    /// </summary>
    /// <param name="entities">The entities to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task AddRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    void Update(
        TEntity entity);

    /// <summary>
    /// Updates multiple existing entities.
    /// </summary>
    /// <param name="entities">The entities to update.</param>
    void UpdateRange(
        IEnumerable<TEntity> entities);

    /// <summary>
    /// Removes an entity from the repository.
    /// </summary>
    /// <param name="entity">The entity to remove.</param>
    void Delete(
        TEntity entity);

    /// <summary>
    /// Removes multiple entities from the repository.
    /// </summary>
    /// <param name="entities">The entities to remove.</param>
    void DeleteRange(
        IEnumerable<TEntity> entities);

    /// <summary>
    /// Removes an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to remove.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task DeleteAsync(
        TId id,
        CancellationToken cancellationToken = default);
}
