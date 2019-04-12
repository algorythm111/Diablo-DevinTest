using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_AUTOEX_COMPANY_FILTER")]
    public partial class EMS_AUTOEX_COMPANY_FILTER
    {
        public EMS_AUTOEX_COMPANY_FILTER()
        {
            EMS_AUTOEX_COMPANY_CONFIG = new HashSet<EMS_AUTOEX_COMPANY_CONFIG>();
            EMS_AUTOEX_COMPANY_LIST = new HashSet<EMS_AUTOEX_COMPANY_LIST>();
        }

        [Key]
        public decimal AUTOEXFILTERID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(100)]
        public string FILTERNAME { get; set; }

        public DateTime? GRANTDATESTART { get; set; }

        public DateTime? GRANTDATEEND { get; set; }

        public string BRANCHES { get; set; }

        public string COMPENSATIONSOURCES { get; set; }

        public string DEPARTMENTS { get; set; }

        public string SECTIONS { get; set; }

        public string SECURITYHOLDERCATEGORIES { get; set; }

        public string SUBSIDIARIES { get; set; }

        public string PLANS { get; set; }

        public string AWARDTYPES { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_AUTOEX_COMPANY_CONFIG> EMS_AUTOEX_COMPANY_CONFIG { get; set; }

        public virtual ICollection<EMS_AUTOEX_COMPANY_LIST> EMS_AUTOEX_COMPANY_LIST { get; set; }
    }
}
