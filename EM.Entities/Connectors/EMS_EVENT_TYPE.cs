using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_EVENT_TYPE")]
    public partial class EMS_EVENT_TYPE
    {
        public EMS_EVENT_TYPE()
        {
            EMS_EVENT_STATUS = new HashSet<EMS_EVENT_STATUS>();
            EMS_TRANSFER_EVENT_LOG = new HashSet<EMS_TRANSFER_EVENT_LOG>();
        }

        [Key]
        public decimal EVENTTYPEID { get; set; }

        [StringLength(100)]
        public string EVENTNAME { get; set; }

        [StringLength(250)]
        public string DESCRIPTION { get; set; }

        [StringLength(50)]
        public string SYSTEM { get; set; }

        public virtual ICollection<EMS_EVENT_STATUS> EMS_EVENT_STATUS { get; set; }

        public virtual ICollection<EMS_TRANSFER_EVENT_LOG> EMS_TRANSFER_EVENT_LOG { get; set; }
    }
}
