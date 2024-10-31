using System;

namespace EM.BusinessLogic.ReportRestriction
{
    public class ReportRestrictionResult
    {
        public decimal RestrictionId { get; set; }
        public string RestrictionName { get; set; }
        public decimal CompanyId { get; set; }
        public string IsDeleted { get; set; }
        public long? LastModUserId { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
