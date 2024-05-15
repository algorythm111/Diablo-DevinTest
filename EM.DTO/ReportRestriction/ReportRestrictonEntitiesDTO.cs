using System;

namespace EM.DTO.ReportRestriction
{
    public class ReportRestrictonEntitiesDTO
    {
        public string RestrictionName { get; set; }
        public decimal CompanyId { get; set; }
        public decimal RestrictionId { get; set; }
        public string IsDeleted { get; set; }
        public decimal LastModUserId { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
