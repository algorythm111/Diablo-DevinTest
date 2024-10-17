using EM.Entities.Companies;
using EM.Entities.Users;
using System;

namespace EM.Entities.Datasource
{
    public class LOGI_EMS_DATASOURCE_MAPPING
    {
        public long Id { get; set; }
        public string DatasourceId { get; set; }
        public decimal? RoleId { get; set; }
        public decimal UserId { get; set; }
        public decimal CompanyId { get; set; }
        public short SecurityLevel { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public decimal? LastModUserId { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }
    }
}
