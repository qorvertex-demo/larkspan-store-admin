using System;

namespace StoreAdmin.Data
{
    public enum CreditVerdict
    {
        Approve,
        NeedsManager,
        Refuse,
    }

    /// <summary>
    /// What staff may do with a phone order on account. The rules the credit
    /// team gave the back-office in 2016: a held account is refused, an order
    /// past the available credit needs a manager, anything else goes through.
    /// </summary>
    public static class CreditDecision
    {
        /// <summary>Orders this far over the available credit are refused outright.</summary>
        public const decimal HardOverLimit = 5000m;

        public static CreditVerdict For(CreditPosition credit, decimal orderTotal)
        {
            if (credit == null)
            {
                throw new ArgumentNullException(nameof(credit));
            }
            if (credit.CreditHold)
            {
                return CreditVerdict.Refuse;
            }
            var over = orderTotal - credit.AvailableCredit;
            if (over <= 0)
            {
                return CreditVerdict.Approve;
            }
            return over > HardOverLimit ? CreditVerdict.Refuse : CreditVerdict.NeedsManager;
        }
    }
}
