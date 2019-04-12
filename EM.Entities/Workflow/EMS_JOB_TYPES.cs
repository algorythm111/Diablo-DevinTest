using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_TYPES")]
    public partial class EMS_JOB_TYPES
    {
        public EMS_JOB_TYPES()
        {
            EMS_APP_SERVICE_REGISTRY = new HashSet<EMS_APP_SERVICE_REGISTRY>();
            EMS_JOB_QUEUE = new HashSet<EMS_JOB_QUEUE>();
        }

        [Key]
        public decimal JOBTYPE { get; set; }

        [Required]
        [StringLength(60)]
        public string JOBTYPEDESCR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_APP_SERVICE_REGISTRY> EMS_APP_SERVICE_REGISTRY { get; set; }

        public virtual ICollection<EMS_JOB_QUEUE> EMS_JOB_QUEUE { get; set; }
    }
}
