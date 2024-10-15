using EM.Entities.ReportRestriction;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports.Logi
{
    [Table("LOGI_EMS_REPORT_CATEGORY")]
    public partial class LOGI_EMS_REPORT_CATEGORY
    {
        public LOGI_EMS_REPORT_CATEGORY()
        {
            LOGI_EMS_REPORT_SUBCATEGORY = new HashSet<LOGI_EMS_REPORT_SUBCATEGORY>();
            EMS_REPORT_RESTRICTION_CATEGORY_VALUE = new HashSet<EMS_REPORT_RESTRICTION_CATEGORY_VALUE>();
        }

        [Key]
        public decimal CATEGORYID { get; set; }

        [Required]
        [StringLength(25)]
        public string CATEGORYNAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<LOGI_EMS_REPORT_SUBCATEGORY> LOGI_EMS_REPORT_SUBCATEGORY { get; set; }
        public virtual ICollection<EMS_REPORT_RESTRICTION_CATEGORY_VALUE> EMS_REPORT_RESTRICTION_CATEGORY_VALUE { get; set; }
    }
}
