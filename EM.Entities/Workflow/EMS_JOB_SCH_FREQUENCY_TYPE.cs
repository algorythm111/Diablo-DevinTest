using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_SCH_FREQUENCY_TYPE")]
    public partial class EMS_JOB_SCH_FREQUENCY_TYPE
    {
        public EMS_JOB_SCH_FREQUENCY_TYPE()
        {
            EMS_JOB_SCH_EVENT = new HashSet<EMS_JOB_SCH_EVENT>();
        }

        [Key]
        public decimal FREQUENCYTYPE { get; set; }

        [Required]
        [StringLength(60)]
        public string FREQUENCYTYPEDESCR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_JOB_SCH_EVENT> EMS_JOB_SCH_EVENT { get; set; }
    }
}
