using EM.DTO.Awards;

namespace EM.DTO.BulkAccountingUpdate
{
    public class BulkExpenseOverrideDTO : ExpenseOverrideDTO
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrEmpty(OwnerName)) return OwnerName;
                if (string.IsNullOrEmpty(FirstName) && string.IsNullOrEmpty(LastName)) return "N/A";
                return LastName + ", " + FirstName + " " + MiddleName;
            }
        }
        public string OwnerName { get; set; }
        public string GrantNumber { get; set; }
        public string EquityHolderCode { get; set; }
    }
}
