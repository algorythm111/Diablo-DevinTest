using EM.Entities.Reports.Logi;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ReportRestriction
{
    [Table("EMS_REPORT_RESTRICTION_REPORT_VALUE")]
    public partial class EMS_REPORT_RESTRICTION_REPORT_VALUE
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long SUBCATEGORYVALUEID { get; set; }
        public decimal REPORTID { get; set; }
        public long LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        //public virtual EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE { get; set; }
        public virtual LOGI_EMS_REPORT LOGI_EMS_REPORT { get; set; }
    }
}