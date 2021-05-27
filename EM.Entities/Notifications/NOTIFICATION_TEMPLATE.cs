namespace EM.Entities.Notifications
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NOTIFICATION_TEMPLATE")]
    public partial class NOTIFICATION_TEMPLATE
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NOTIFICATION_TEMPLATE()
        {
            NOTIFICATION_TYPE_TEMPLATE = new HashSet<NOTIFICATION_TYPE_TEMPLATE>();
        }

        [Key]
        public decimal TEMPLATEID { get; set; }

        [Required]
        [StringLength(50)]
        public string TEMPLATECODE { get; set; }

        [StringLength(100)]
        public string SUBJECT { get; set; }

        public string BODY { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<NOTIFICATION_TYPE_TEMPLATE> NOTIFICATION_TYPE_TEMPLATE { get; set; }
    }
}
