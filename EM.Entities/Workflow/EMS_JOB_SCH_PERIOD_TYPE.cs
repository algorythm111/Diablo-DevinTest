using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_SCH_PERIOD_TYPE")]
    public partial class EMS_JOB_SCH_PERIOD_TYPE
    {
        [Key]
        public decimal PERIODTYPE { get; set; }

        [Required]
        [StringLength(200)]
        public string PERIODTYPEDESCR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }
    }
}
