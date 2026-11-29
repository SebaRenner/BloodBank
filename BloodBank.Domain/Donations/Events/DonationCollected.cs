using BloodBank.Domain.Common;

namespace BloodBank.Domain.Donations.Events;

public record DonationCollected(Guid DonationId, DateTimeOffset CollectedAt, Volume Volume) : DomainEvent(DonationId);
