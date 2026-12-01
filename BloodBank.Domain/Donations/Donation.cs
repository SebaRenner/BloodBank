using BloodBank.Domain.Common;
using BloodBank.Domain.Donations.Events;

namespace BloodBank.Domain.Donations;

public class Donation : AggregateRoot
{
    public Guid DonorId { get; private set; }

    public DonationStatus Status { get; private set; }

    public DateTimeOffset? CollectedAt { get; private set; }

    public Volume? Volume { get; private set; }

    public DateTimeOffset? SplitAt { get; private set; }

    public string? BlockedReason { get; private set; }

    private Donation() { }

    public static Donation Register(Guid donorId)
    {
        var donation = new Donation();

        donation.AddEvent(new DonationRegistered(Guid.NewGuid(), donorId));

        return donation;
    }

    public void Collect(DateTimeOffset collectedAt, Volume volume)
    {
        if (Status != DonationStatus.Registered)
            throw new InvalidOperationException($"Donation: {Id} must be registered to be collected, but is {Status}.");

        AddEvent(new DonationCollected(Id, collectedAt, volume));
    }

    public void SendForTesting()
    {
        if (Status != DonationStatus.Collected)
            throw new InvalidOperationException($"Donation: {Id} must be collected to be sent for testing, but is {Status}.");

        AddEvent(new DonationSentForTesting(Id));
    }

    public void MarkAsSplit(DateTimeOffset splitAt)
    {
        if (Status == DonationStatus.Registered)
            throw new InvalidOperationException($"Donation: {Id} must be collected to be split, but is {Status}.");

        if (Status == DonationStatus.Blocked)
            throw new InvalidOperationException($"Donation: {Id} is blocked and cannot be split.");

        if (SplitAt is not null)
            throw new InvalidOperationException($"Donation: {Id} was already split.");

        AddEvent(new DonationSplit(Id, splitAt));
    }

    public void Clear(BloodGroup bloodGroup)
    {
        if (Status != DonationStatus.SentForTesting)
            throw new InvalidOperationException($"Donation: {Id} must be marked as sent for testing, but is {Status}.");

        AddEvent(new DonationCleared(Id, bloodGroup));
    }


    public void Block(string reason)
    {
        if (Status == DonationStatus.Blocked)
            return;

        AddEvent(new DonationBlocked(Id, reason));
    }

    protected override void Apply(DomainEvent domainEvent)
    {
        switch (domainEvent)
        {
            case DonationRegistered e: On(e); break;
            case DonationCollected e: On(e); break;
            case DonationSentForTesting e: On(e); break;
            case DonationSplit e: On(e); break;
            case DonationCleared e: On(e); break;
            case DonationBlocked e: On(e); break;
            default: throw new InvalidOperationException($"Unhandled event {domainEvent.GetType().Name}");
        }
    }

    private void On(DonationRegistered e)
    {
        Id = e.DonationId;
        DonorId = e.DonorId;
        Status = DonationStatus.Registered;
    }

    private void On(DonationCollected e)
    {
        Volume = e.Volume;
        CollectedAt = e.CollectedAt;
        Status = DonationStatus.Collected;
    }

    private void On(DonationSentForTesting _)
    {
        Status = DonationStatus.SentForTesting;
    }

    private void On(DonationSplit e)
    {
        SplitAt = e.SplitAt;
    }

    private void On(DonationCleared _)
    {
        Status = DonationStatus.Cleared;
    }

    private void On(DonationBlocked e)
    {
        Status = DonationStatus.Blocked;
        BlockedReason = e.Reason;
    }
}
