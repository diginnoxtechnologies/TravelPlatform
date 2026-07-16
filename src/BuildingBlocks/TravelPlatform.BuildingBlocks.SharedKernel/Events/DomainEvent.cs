using TravelPlatform.BuildingBlocks.SharedKernel.Abstractions;

namespace TravelPlatform.BuildingBlocks.SharedKernel.Events;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        OccurredOnUtc = DateTime.UtcNow;
    }

    public DateTime OccurredOnUtc { get; }
}