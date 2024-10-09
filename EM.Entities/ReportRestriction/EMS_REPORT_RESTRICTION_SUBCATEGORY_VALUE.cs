using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ReportRestriction
{
    [Table("EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE")]
    public partial class EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
    {
        public EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE()
        {
            EMS_REPORT_RESTRICTION_REPORT_VALUE = new HashSet<EMS_REPORT_RESTRICTION_REPORT_VALUE>();
        }
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long REPORTRESTRICTIONCATEGORYVALUEID { get; set; }
        public decimal SUBCATEGORYID { get; set; }

        public string INCLUDEALLREPORTS { get; set; }

        public long LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        //public virtual EMS_REPORT_RESTRICTION_CATEGORY_VALUE EMS_REPORT_RESTRICTION_CATEGORY_VALUE { get; set; }
        public virtual ICollection<EMS_REPORT_RESTRICTION_REPORT_VALUE> EMS_REPORT_RESTRICTION_REPORT_VALUE { get; set; }
    }
}
