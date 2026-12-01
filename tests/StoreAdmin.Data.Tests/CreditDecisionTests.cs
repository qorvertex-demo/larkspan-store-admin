using System;
using StoreAdmin.Data;
using Xunit;

public class CreditDecisionTests
{
    private static CreditPosition Account(decimal available, bool hold = false) =>
        new CreditPosition { CustomerNo = "C-000042", AvailableCredit = available, CreditHold = hold };

    [Fact]
    public void AnOrderWithinTheAvailableCreditIsApproved() =>
        Assert.Equal(CreditVerdict.Approve, CreditDecision.For(Account(1000m), 1000m));

    [Fact]
    public void AHeldAccountIsRefusedWhateverTheAmount() =>
        Assert.Equal(CreditVerdict.Refuse, CreditDecision.For(Account(1000m, hold: true), 1m));

    [Fact]
    public void AnOrderOverTheCreditNeedsAManager() =>
        Assert.Equal(CreditVerdict.NeedsManager, CreditDecision.For(Account(1000m), 1000.01m));

    [Fact]
    public void AnOrderFarOverTheCreditIsRefused()
    {
        Assert.Equal(CreditVerdict.NeedsManager, CreditDecision.For(Account(0m), CreditDecision.HardOverLimit));
        Assert.Equal(CreditVerdict.Refuse, CreditDecision.For(Account(0m), CreditDecision.HardOverLimit + 0.01m));
    }

    [Fact]
    public void ANegativeAvailableCreditCountsAgainstTheOrder() =>
        Assert.Equal(CreditVerdict.NeedsManager, CreditDecision.For(Account(-200m), 100m));

    [Fact]
    public void NoPositionIsAnError() =>
        Assert.Throws<ArgumentNullException>(() => CreditDecision.For(null, 1m));
}
