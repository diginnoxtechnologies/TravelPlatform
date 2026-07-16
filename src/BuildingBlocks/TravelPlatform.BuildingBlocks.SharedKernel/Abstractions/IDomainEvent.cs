namespace TravelPlatform.BuildingBlocks.SharedKernel.Abstractions;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}