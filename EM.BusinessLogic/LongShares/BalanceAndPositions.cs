using System.Collections.Generic;

namespace EM.BusinessLogic.LongShares
{
    /// <summary>
    /// Represents balance and position information for a specific TDA account.
    /// </summary>
    public class BalanceAndPositions
    {
        /// <summary>
        /// Gets or sets the associated TDA account number.
        /// </summary>
        /// <value>A <see cref="string"/> representing the TDA account number.</value>
        public string AccountNumber { get; set; }

        /// <summary>
        /// Gets or sets the account balance in the associated account.
        /// </summary>
        /// <value>A <see cref="decimal"/> representing the blanace in the associated account.</value>
        public decimal CashBalance { get; set; }

        /// <summary>
        /// Gets or sets the collection of securities in the associated account.
        /// </summary>
        /// <value>A collection of <see cref="AccountSecurity"/> representing the securities
        /// in the associated account.</value>
        public List<AccountSecurity> Securities { get; set; }
    }
}