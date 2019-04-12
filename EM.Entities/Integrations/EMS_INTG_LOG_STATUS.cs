using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_LOG_STATUS")]
    public partial class EMS_INTG_LOG_STATUS
    {
        public EMS_INTG_LOG_STATUS()
        {
            EMS_INTG_EVENT_LOG = new HashSet<EMS_INTG_EVENT_LOG>();
        }

        [Key]
        [StringLength(50)]
        public string STATUSCODE { get; set; }

        [StringLength(100)]
        public string STATUSDESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_INTG_EVENT_LOG> EMS_INTG_EVENT_LOG { get; set; }
    }
}
