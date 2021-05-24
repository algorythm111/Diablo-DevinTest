using EM.Entities.PartnerIntegration;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace EM.Entities.Notifications
{
    [Table("NOTIFICATION_TYPE_TEMPLATE")]
    public class NOTIFICATION_TYPE_TEMPLATE
    {
        [SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NOTIFICATION_TYPE_TEMPLATE()
        {
            //NOTIFICATION_QUEUE = new HashSet<NOTIFICATION_QUEUE>();
        }

        [Key]
        public decimal TYPETEMPLATEID { get; set; }

        public decimal TYPEID { get; set; }

        public decimal TEMPLATEID { get; set; }

        public string TYPEDEFAULT { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<NOTIFICATION_QUEUE> NOTIFICATION_QUEUE { get; set; }

        public virtual NOTIFICATION_TEMPLATE NOTIFICATION_TEMPLATE { get; set; }

        public virtual NOTIFICATION_TYPE NOTIFICATION_TYPE { get; set; }

        public virtual ICollection<NOTIFICATION_AUTOMATION> NOTIFICATION_AUTOMATIONS { get; set; } = new HashSet<NOTIFICATION_AUTOMATION>();

        public virtual ICollection<PARTINT_NOTIFICATION> PARTINT_NOTIFICATIONS { get; set; } = new HashSet<PARTINT_NOTIFICATION>();
    }
}