using EM.BusinessLogic.Awards.Overrides;

namespace EM.BusinessLogic.BulkAccountingUpdate
{
    /// <summary>
    /// Business Object for Bulk Expense Override
    /// </summary>
    public class BulkExpenseOverride : ExpenseOverride
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(OwnerName)) return OwnerName;
                if (string.IsNullOrWhiteSpace(FirstName) && string.IsNullOrWhiteSpace(LastName)) return "N/A";
                return LastName + ", " + FirstName + " " + MiddleName;
            }
        }
        public string OwnerName { get; set; }
        public string GrantNumber { get; set; }
        public string EquityHolderCode { get; set; }
        public int GrantId { get; set; }
        public string GrantType { get; set; }
        public string Currency { get; set; }

    }
}
