namespace TravelPlatform.BuildingBlocks.SharedKernel.Primitives;

/// <summary>
/// Base type for strongly typed identifiers.
/// </summary>
public abstract record StronglyTypedId<TValue>(TValue Value)
    where TValue : notnull
{
    public override string ToString() => Value.ToString() ?? string.Empty;
}