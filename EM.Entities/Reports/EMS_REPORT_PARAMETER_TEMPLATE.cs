using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_PARAMETER_TEMPLATE")]
    public partial class EMS_REPORT_PARAMETER_TEMPLATE
    {
        public EMS_REPORT_PARAMETER_TEMPLATE()
        {
            EMS_REPORT_PARAMETER_GROUP1 = new HashSet<EMS_REPORT_PARAMETER_GROUP1>();
        }

        [Key]
        public decimal TEMPLATEID { get; set; }

        [Required]
        [StringLength(250)]
        public string NAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? SORTORDER { get; set; }

        public virtual ICollection<EMS_REPORT_PARAMETER_GROUP1> EMS_REPORT_PARAMETER_GROUP1 { get; set; }
    }
}
