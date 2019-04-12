using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_PARAMETER_GROUP")]
    public partial class EMS_REPORT_PARAMETER_GROUP
    {
        public EMS_REPORT_PARAMETER_GROUP()
        {
            EMS_REPORT_DISPLAY_PARM_GROUP = new HashSet<EMS_REPORT_DISPLAY_PARM_GROUP>();
        }

        [Key]
        [StringLength(15)]
        public string PARAMETERGROUPCODE { get; set; }

        [Required]
        [StringLength(250)]
        public string PARAMETERGROUPNAME { get; set; }

        public decimal? PRIORITYORDER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_REPORT_DISPLAY_PARM_GROUP> EMS_REPORT_DISPLAY_PARM_GROUP { get; set; }
    }
}
