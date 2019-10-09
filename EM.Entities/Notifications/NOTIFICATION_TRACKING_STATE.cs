namespace EM.Entities.Notifications
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NOTIFICATION_TRACKING_STATE")]
    public partial class NOTIFICATION_TRACKING_STATE
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NOTIFICATION_TRACKING_STATE()
        {
            NOTIFICATION_QUEUE = new HashSet<NOTIFICATION_QUEUE>();
        }

        [Key]
        public decimal TRACKINGSTATEID { get; set; }

        [StringLength(25)]
        public string TRACKINGSTATECODE { get; set; }

        [StringLength(250)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<NOTIFICATION_QUEUE> NOTIFICATION_QUEUE { get; set; }
    }
}
