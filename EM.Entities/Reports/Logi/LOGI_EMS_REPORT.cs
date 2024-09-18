using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports.Logi
{
    [Table("LOGI_EMS_REPORT")]
    public partial class LOGI_EMS_REPORT
    {
        public LOGI_EMS_REPORT()
        {
            LOGI_EMS_REPORT_COMPANY = new HashSet<LOGI_EMS_REPORT_COMPANY>();
            LOGI_EMS_REPORT_CAT_SUBCAT_MAP = new HashSet<LOGI_EMS_REPORT_CAT_SUBCAT_MAP>();
            LOGI_EMS_REPORT_COMPANY_MAP = new HashSet<LOGI_EMS_REPORT_COMPANY_MAP>();
        }


        [Key]
        public decimal REPORTID { get; set; }

        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [StringLength(100)]
        public string DUNDASREPORTID { get; set; }

        [StringLength(100)]
        public string REPORTNAME { get; set; }

        [StringLength(1000)]
        public string REPORTDESCRIPTION { get; set; }

        [StringLength(32)]
        public string ComposerDashboardId { get; set; }

        [StringLength(70)]
        public string STOREDPROCNAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(30)]
        public string TEMPTBL { get; set; }

        [StringLength(1)]
        public string ISDELETED { get; set; }

        [StringLength(1)]
        public string ISYSTEMGENERATED { get; set; }

        [StringLength(1)]
        public string ISADHOCREPORT { get; set; }

        [StringLength(1)]
        public string CUSTOMIZABLE { get; set; }

        public virtual ICollection<LOGI_EMS_REPORT_COMPANY> LOGI_EMS_REPORT_COMPANY { get; set; }

        public virtual ICollection<LOGI_EMS_REPORT_CAT_SUBCAT_MAP> LOGI_EMS_REPORT_CAT_SUBCAT_MAP { get; set; }

        public virtual ICollection<LOGI_EMS_REPORT_COMPANY_MAP> LOGI_EMS_REPORT_COMPANY_MAP { get; set; }
    }
}
