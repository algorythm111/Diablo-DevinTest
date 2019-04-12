using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_DISPLAY_PARM_GROUP")]
    public partial class EMS_REPORT_DISPLAY_PARM_GROUP
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(15)]
        public string PARAMETERGROUPCODE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }

        public virtual EMS_REPORT_PARAMETER_GROUP EMS_REPORT_PARAMETER_GROUP { get; set; }
    }
}
