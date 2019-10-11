namespace EM.Entities.Notifications
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NOTIFICATION_QUEUE_STATE")]
    public partial class NOTIFICATION_QUEUE_STATE
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NOTIFICATION_QUEUE_STATE()
        {
            NOTIFICATION_QUEUE = new HashSet<NOTIFICATION_QUEUE>();
        }

        [Key]
        public decimal QUEUESTATEID { get; set; }

        [StringLength(25)]
        public string QUEUESTATECODE { get; set; }

        [StringLength(250)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<NOTIFICATION_QUEUE> NOTIFICATION_QUEUE { get; set; }
    }
}
