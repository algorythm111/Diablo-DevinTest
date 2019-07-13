using EM.Entities.Notifications;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.PartnerIntegration
{
    [Table("PARTINT_NOTIFICATION")]
    public partial class PARTINT_NOTIFICATION
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PARTINT_NOTIFICATION()
        {
            PARTINT_NOTIFICATION_SCHEDULE = new HashSet<PARTINT_NOTIFICATION_SCHEDULE>();
        }

        [Key]
        public decimal PARTINTNOTIFICATIONID { get; set; }

        public decimal TYPETEMPLATEID { get; set; }

        public decimal PARTNERID { get; set; }

        public virtual NOTIFICATION_TYPE_TEMPLATE NOTIFICATION_TYPE_TEMPLATE { get; set; }

        public virtual PARTINT_PARTNER PARTINT_PARTNER { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PARTINT_NOTIFICATION_SCHEDULE> PARTINT_NOTIFICATION_SCHEDULE { get; set; }
    }
}
