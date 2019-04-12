using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_EVENT_STATUS")]
    public partial class EMS_EVENT_STATUS
    {
        public EMS_EVENT_STATUS()
        {
            EMS_TRANSFER_EVENT_LOG = new HashSet<EMS_TRANSFER_EVENT_LOG>();
        }

        [Required]
        [StringLength(10)]
        public string STATUSCODE { get; set; }

        [Key]
        public decimal EVENTSTATUSID { get; set; }

        public decimal EVENTTYPEID { get; set; }

        [StringLength(250)]
        public string DESCRIPTION { get; set; }

        public virtual ICollection<EMS_TRANSFER_EVENT_LOG> EMS_TRANSFER_EVENT_LOG { get; set; }

        public virtual EMS_EVENT_TYPE EMS_EVENT_TYPE { get; set; }
    }
}
