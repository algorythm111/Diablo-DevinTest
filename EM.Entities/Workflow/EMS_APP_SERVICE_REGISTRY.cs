using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Importer;

namespace EM.Entities.Workflow
{
    [Table("EMS_APP_SERVICE_REGISTRY")]
    public partial class EMS_APP_SERVICE_REGISTRY
    {
        public EMS_APP_SERVICE_REGISTRY()
        {
            IMP_IMPORTERPARAMETERTABLE = new HashSet<IMP_IMPORTERPARAMETERTABLE>();
        }

        [Key]
        [Column(Order = 0)]
        [StringLength(12)]
        public string SERVICENAME { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(60)]
        public string MACHINENAME { get; set; }

        public DateTime REGISTERED_DATE { get; set; }

        public decimal JOBTYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string ACTIVE_FLAG { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime? HEARTBEATTIMESTAMP { get; set; }

        [StringLength(1)]
        public string MONITOR_FLAG { get; set; }

        public decimal? SID { get; set; }

        [Column("SERIAL#")]
        public decimal? SERIAL_ { get; set; }

        public virtual EMS_APP_SERVICE_PRIORITY_OVR EMS_APP_SERVICE_PRIORITY_OVR { get; set; }

        public virtual EMS_JOB_TYPES EMS_JOB_TYPES { get; set; }

        public virtual EMS_APP_SERVICE_VALIDATION EMS_APP_SERVICE_VALIDATION { get; set; }

        public virtual ICollection<IMP_IMPORTERPARAMETERTABLE> IMP_IMPORTERPARAMETERTABLE { get; set; }
    }
}
