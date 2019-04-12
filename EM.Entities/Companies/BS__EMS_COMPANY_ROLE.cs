using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Reports;
using EM.Entities.Users;

namespace EM.Entities.Companies
{
    [Table("BS__EMS_COMPANY_ROLE")]
    public partial class BS__EMS_COMPANY_ROLE
    {
        public BS__EMS_COMPANY_ROLE()
        {
            EMS_REPORT_ROLE_VISIBILITY = new HashSet<EMS_REPORT_ROLE_VISIBILITY>();
            BS__EMS_COMPANY_ROLE_USER = new HashSet<BS__EMS_COMPANY_ROLE_USER>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal COMPANYID { get; set; }

        [StringLength(50)]
        public string ROLENAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string USENEWUX { get; set; }

        [StringLength(1)]
        public string ENABLECLASSICUX { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_REPORT_ROLE_VISIBILITY> EMS_REPORT_ROLE_VISIBILITY { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual ICollection<BS__EMS_COMPANY_ROLE_USER> BS__EMS_COMPANY_ROLE_USER { get; set; }
    }
}
