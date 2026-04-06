using MassTransit;

namespace SharedKernel;

public interface IDomainEvent : CorrelatedBy<Guid>
{
    DateTime OccurredOn { get; }
}
