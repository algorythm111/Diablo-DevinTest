using EM.Entities.Connectors;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.PartnerIntegration
{
    [Table("PARTINT_NOTIFICATION_SCHEDULE")]
    public partial class PARTINT_NOTIFICATION_SCHEDULE
    {
        public PARTINT_NOTIFICATION_SCHEDULE() { }

        [Key]
        public decimal PARTINTNOTIFICATIONSCHEDULEID { get; set; }

        public decimal PARTINTNOTIFICATIONID { get; set; }

        public decimal SCHEDULEID { get; set; }

        public virtual PARTINT_NOTIFICATION PARTINT_NOTIFICATION { get; set; }

        public virtual EMS_SCHEDULE EMS_SCHEDULE { get; set; }
    }
}
