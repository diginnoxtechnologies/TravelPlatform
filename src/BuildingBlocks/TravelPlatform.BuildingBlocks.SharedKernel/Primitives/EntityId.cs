namespace TravelPlatform.BuildingBlocks.SharedKernel.Primitives;

/// <summary>
/// Generic entity identifier.
/// </summary>
public sealed record EntityId(Guid Value)
    : StronglyTypedId<Guid>(Value)
{
    public static EntityId New()
        => new(Guid.NewGuid());
}