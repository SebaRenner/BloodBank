using BloodBank.Domain.Common;

namespace BloodBank.Domain.Donations.Events;

public record DonationCleared(Guid DonationId, BloodGroup BloodGroup) : DomainEvent(DonationId);
