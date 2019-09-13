namespace EM.Entities.Notifications
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NOTIFICATION_TYPE_TEMPLATE")]
    public partial class NOTIFICATION_TYPE_TEMPLATE
    {
        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NOTIFICATION_TYPE_TEMPLATE()
        {
            //NOTIFICATION_QUEUE = new HashSet<NOTIFICATION_QUEUE>();
        }

        [Key]
        public decimal TYPETEMPLATEID { get; set; }

        public decimal TYPEID { get; set; }

        public decimal? TEMPLATEID { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<NOTIFICATION_QUEUE> NOTIFICATION_QUEUE { get; set; }

        public virtual NOTIFICATION_TEMPLATE NOTIFICATION_TEMPLATE { get; set; }

        public virtual NOTIFICATION_TYPE NOTIFICATION_TYPE { get; set; }
    }
}
