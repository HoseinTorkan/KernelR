namespace KernelR.Domain.ValueObjects.Abstraction;

/// <summary>
/// Defines a marker interface for value objects in the domain model.
/// </summary>
/// <remarks>
/// <para>
/// A value object is defined by its attributes rather than by a unique identity.
/// Its equality is based on the values it contains.
/// </para>
/// <para>
/// Implementing types are expected to be immutable and to maintain their own
/// validity invariants.
/// </para>
/// <para>
/// This interface enables value objects to be identified through a common
/// contract without requiring them to inherit from a shared base class.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// public readonly record struct Email : IValueObject
/// {
///     // ...
/// }
/// </code>
/// </example>
public interface IValueObject;
