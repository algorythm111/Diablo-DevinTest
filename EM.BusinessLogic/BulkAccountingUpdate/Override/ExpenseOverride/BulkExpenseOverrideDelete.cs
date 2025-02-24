using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride
{
    /// <summary>
    /// This class represent all data-points for expense override delete action.
    /// </summary>
    public class BulkExpenseOverrideDelete
    {
        public long GrantId { get; set; }
        public string GrantType { get; set; }
        public DateTime? AsOfDate { get; set; }
    }
}
