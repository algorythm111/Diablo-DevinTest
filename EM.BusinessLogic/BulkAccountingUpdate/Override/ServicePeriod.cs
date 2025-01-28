using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override
{
    /// <summary>
    /// This class represent all data-points for service-period override.
    /// </summary>
    public class ServicePeriod : BaseBulkAccountingOverride
    {
        public long OverrideId { get; set; }
        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(OwnerName)) return OwnerName;
                if (string.IsNullOrWhiteSpace(FirstName) && string.IsNullOrWhiteSpace(LastName)) return "N/A";
                return LastName + ", " + FirstName + " " + MiddleName;
            }
        }

        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string UnamortizedExpense { get; set; }
    }
}
