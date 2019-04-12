using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_APP_SERVICE_VALIDATION")]
    public partial class EMS_APP_SERVICE_VALIDATION
    {
        public EMS_APP_SERVICE_VALIDATION()
        {
            EMS_APP_SERVICE_REGISTRY = new HashSet<EMS_APP_SERVICE_REGISTRY>();
        }

        [Key]
        [StringLength(12)]
        public string SERVICENAME { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public decimal HEARTBEATINTERVALMINUTES { get; set; }

        [StringLength(1)]
        public string MONITOR_FLAG { get; set; }

        public decimal HEARTBEATALERTTHRESHOLDSECONDS { get; set; }

        public virtual ICollection<EMS_APP_SERVICE_REGISTRY> EMS_APP_SERVICE_REGISTRY { get; set; }
    }
}
