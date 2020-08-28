using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Notifications
{
    [Table("NOTIFICATION_TYPE")]
    public partial class NOTIFICATION_TYPE
    {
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

        [Required]
        [StringLength(1)]
        public string SYSTEMTYPE { get; set; }

        public virtual ICollection<NOTIFICATION_TYPE_GROUP> NOTIFICATION_TYPE_GROUPS { get; set; }

        public virtual ICollection<NOTIFICATION_TYPE_TEMPLATE> NOTIFICATION_TYPE_TEMPLATE { get; set; }
    }
}
