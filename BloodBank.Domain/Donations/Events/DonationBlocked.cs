using BloodBank.Domain.Common;

namespace BloodBank.Domain.Donations.Events;

public record DonationBlocked(Guid DonationId, string Reason) : DomainEvent(DonationId);
