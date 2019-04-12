using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_APP_SERVICE_PRIORITY_OVR")]
    public partial class EMS_APP_SERVICE_PRIORITY_OVR
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(12)]
        public string SERVICENAME { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(60)]
        public string MACHINENAME { get; set; }

        public decimal JOBTYPE { get; set; }

        public decimal HIGHPRIORITYROLE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_APP_SERVICE_REGISTRY EMS_APP_SERVICE_REGISTRY { get; set; }
    }
}
