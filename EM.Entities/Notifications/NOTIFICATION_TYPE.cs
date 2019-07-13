namespace EM.Entities.Notifications
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("NOTIFICATION_TYPE")]
    public partial class NOTIFICATION_TYPE
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NOTIFICATION_TYPE()
        {
            NOTIFICATION_TYPE_TEMPLATE = new HashSet<NOTIFICATION_TYPE_TEMPLATE>();
        }

        [Key]
        public decimal TYPEID { get; set; }

        [Required]
        [StringLength(25)]
        public string TYPECODE { get; set; }

        [Required]
        [StringLength(100)]
        public string NAME { get; set; }

        [StringLength(500)]
        public string DESCRIPTION { get; set; }

        public decimal? NOTIFICATIONGROUPID { get; set; }

        [Required]
        [StringLength(1)]
        public string SYSTEMTYPE { get; set; }

        public virtual NOTIFICATION_GROUP NOTIFICATION_GROUP { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<NOTIFICATION_TYPE_TEMPLATE> NOTIFICATION_TYPE_TEMPLATE { get; set; }
    }
}
