using EM.DTO.Awards;

namespace EM.DTO.BulkAccountingUpdate
{
    public class BulkExpenseOverrideDTO : ExpenseOverrideDTO
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string OwnerName { get; set; }
        public string GrantNumber { get; set; }
        public string EquityHolderCode { get; set; }
    }
}
