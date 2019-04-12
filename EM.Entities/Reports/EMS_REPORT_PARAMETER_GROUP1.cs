using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_PARAMETER_GROUP1")]
    public partial class EMS_REPORT_PARAMETER_GROUP1
    {
        public EMS_REPORT_PARAMETER_GROUP1()
        {
            EMS_REPORT_DISPLAY_PARM_GROUP1 = new HashSet<EMS_REPORT_DISPLAY_PARM_GROUP1>();
            EMS_REPORT_PARAMETER_GROUP2 = new HashSet<EMS_REPORT_PARAMETER_GROUP2>();
        }

        [Key]
        public decimal PARAMETERGROUPID { get; set; }

        [Required]
        [StringLength(40)]
        public string PARAMETERGROUPCODE { get; set; }

        public decimal TEMPLATEID { get; set; }

        [Required]
        [StringLength(250)]
        public string PARAMETERGROUPNAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? SORTORDER { get; set; }

        public virtual ICollection<EMS_REPORT_DISPLAY_PARM_GROUP1> EMS_REPORT_DISPLAY_PARM_GROUP1 { get; set; }

        public virtual EMS_REPORT_PARAMETER_TEMPLATE EMS_REPORT_PARAMETER_TEMPLATE { get; set; }

        public virtual ICollection<EMS_REPORT_PARAMETER_GROUP2> EMS_REPORT_PARAMETER_GROUP2 { get; set; }
    }
}
