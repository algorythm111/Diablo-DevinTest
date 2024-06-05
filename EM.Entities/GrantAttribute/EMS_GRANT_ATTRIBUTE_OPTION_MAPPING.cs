using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Users;
using System;

namespace EM.Entities.GrantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_GRANT_ATTRIBUTE_OPTION_MAPPING entity type.
    /// </summary>
    public class EMS_GRANT_ATTRIBUTE_OPTION_MAPPING
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public decimal GrantId { get; set; }
        public decimal GrantAttributeId { get; set; }
        public string GrantAttributeValue { get; set; }
        public string Source { get; set; }

        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual EMS_GRANT_ATTRIBUTE EMS_GRANT_ATTRIBUTE { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
