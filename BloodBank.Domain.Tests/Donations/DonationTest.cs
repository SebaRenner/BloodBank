using BloodBank.Domain.Common;
using BloodBank.Domain.Donations;
using BloodBank.Domain.Donations.Events;

namespace BloodBank.Domain.Tests.Donations;

public class DonationTest
{
    [Fact]
    public void Test_Donation_Register()
    {
        // Arrange
        var donorId = Guid.NewGuid();

        // Act
        var donation = Donation.Register(donorId);

        // Assert
        Assert.NotEqual(Guid.Empty, donation.Id);
        Assert.Equal(donorId, donation.DonorId);
        Assert.Equal(DonationStatus.Registered, donation.Status);
        Assert.Single(donation.Events);
        Assert.IsType<DonationRegistered>(donation.Events.First());
    }

    [Fact]
    public void Test_Donation_Collect()
    {
        // Arrange
        var donorId = Guid.NewGuid();
        var collectedAt = new DateTimeOffset(2026, 11, 21, 12, 0, 0, TimeSpan.Zero);
        var volume = new Volume(450);
        var donation = Donation.Register(donorId);

        // Act
        donation.Collect(collectedAt, volume);

        // Assert
        Assert.Equal(collectedAt, donation.CollectedAt);
        Assert.Equal(volume, donation.Volume);
        Assert.Equal(DonationStatus.Collected, donation.Status);
        Assert.Equal(2, donation.Events.Count);
        Assert.IsType<DonationCollected>(donation.Events.Last());
    }

    [Fact]
    public void Test_Donation_Collect_AlreadyCollected()
    {
        // Arrange
        var donorId = Guid.NewGuid();
        var collectedAt = new DateTimeOffset(2026, 11, 21, 12, 0, 0, TimeSpan.Zero);
        var volume = new Volume(450);
        var donation = Donation.Register(donorId);

        donation.Collect(collectedAt, volume);

        // Act
        var act = () => donation.Collect(collectedAt, volume);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal(2, donation.Events.Count);
    }

    [Fact]
    public void Test_Donation_SendForTesting()
    {
        // Arrange
        var donation = CreateCollectedDonation();

        // Act
        donation.SendForTesting();

        // Assert
        Assert.Equal(DonationStatus.SentForTesting, donation.Status);
        Assert.Equal(3, donation.Events.Count);
        Assert.IsType<DonationSentForTesting>(donation.Events.Last());
    }

    [Fact]
    public void Test_Donation_SendForTesting_NotCollected()
    {
        // Arrange
        var donorId = Guid.NewGuid();
        var donation = Donation.Register(donorId);

        // Act
        var act = () => donation.SendForTesting();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Single(donation.Events);
    }

    [Fact]
    public void Test_Donation_SendForTesting_AlreadySent()
    {
        // Arrange
        var donation = CreateCollectedDonation();
        donation.SendForTesting();

        // Act
        var act = () => donation.SendForTesting();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal(3, donation.Events.Count);
    }

    [Fact]
    public void Test_Donation_Clear()
    {
        // Arrange
        var bloodGroup = BloodGroup.OPositive;
        var donation = CreateCollectedDonation();
        donation.SendForTesting();

        // Act
        donation.Clear(bloodGroup);

        // Assert
        Assert.Equal(DonationStatus.Cleared, donation.Status);
        Assert.Equal(4, donation.Events.Count);
        var cleared = Assert.IsType<DonationCleared>(donation.Events.Last());
        Assert.Equal(bloodGroup, cleared.BloodGroup);
    }

    [Fact]
    public void Test_Donation_Clear_NotSentForTesting()
    {
        // Arrange
        var bloodGroup = BloodGroup.OPositive;
        var donation = CreateCollectedDonation();

        // Act
        var act = () => donation.Clear(bloodGroup);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal(2, donation.Events.Count);
    }

    [Fact]
    public void Test_Donation_Block()
    {
        // Arrange
        var donation = CreateCollectedDonation();
        var reason = "HIV reactive";
        donation.SendForTesting();

        // Act
        donation.Block(reason);

        // Assert
        Assert.Equal(DonationStatus.Blocked, donation.Status);
        Assert.Equal(4, donation.Events.Count);
        Assert.IsType<DonationBlocked>(donation.Events.Last());
        Assert.Equal(reason, donation.BlockedReason);
    }

    [Fact]
    public void Test_Donation_Block_AlreadyBlocked()
    {
        // Arrange
        var donation = CreateCollectedDonation();
        var reason = "HIV reactive";
        donation.SendForTesting();
        donation.Block(reason);

        // Act
        donation.Block("Another reason");

        // Assert
        Assert.Equal(DonationStatus.Blocked, donation.Status);
        Assert.Equal(4, donation.Events.Count);
        Assert.IsType<DonationBlocked>(donation.Events.Last());
        Assert.Equal(reason, donation.BlockedReason);
    }

    private static Donation CreateCollectedDonation()
    {
        var donorId = Guid.NewGuid();
        var collectedAt = new DateTimeOffset(2026, 11, 21, 12, 0, 0, TimeSpan.Zero);
        var volume = new Volume(450);
        var donation = Donation.Register(donorId);

        donation.Collect(collectedAt, volume);

        return donation;
    }
}
