namespace EM.Entities.Notifications
{
    using EM.Entities.Features;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("NOTIFICATION_GROUP")]
    public partial class NOTIFICATION_GROUP
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NOTIFICATION_GROUP()
        {
            NOTIFICATION_TYPE = new HashSet<NOTIFICATION_TYPE>();
        }

        [Key]
        public decimal NOTIFICATIONGROUPID { get; set; }

        [Required]
        [StringLength(25)]
        public string NOTIFICATIONGROUPCODE { get; set; }

        [StringLength(500)]
        public string DESCRIPTION { get; set; }

        public decimal? FEATUREID { get; set; }

        public virtual EMS_FEATURE EMS_FEATURE { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<NOTIFICATION_TYPE> NOTIFICATION_TYPE { get; set; }
    }
}
