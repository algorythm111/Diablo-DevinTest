using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Notifications
{
    [Table("NOTIFICATION_AUTOMATION")]
    public partial class NOTIFICATION_AUTOMATION
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NOTIFICATION_AUTOMATION()
        {
            NOTIFICATION_SCHEDULE = new HashSet<NOTIFICATION_SCHEDULE>();
        }

        [Key]
        public decimal NOTIFICATIONAUTOMATIONID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(1)]
        public string ENABLED { get; set; }

        public decimal TYPETEMPLATEID { get; set; }

        public DateTime? LASTRUN { get; set; }

        [StringLength(1)]
        public string TYPETEMPLATEEDITABLE { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual NOTIFICATION_TYPE_TEMPLATE NOTIFICATION_TYPE_TEMPLATE { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<NOTIFICATION_SCHEDULE> NOTIFICATION_SCHEDULE { get; set; }
    }
}