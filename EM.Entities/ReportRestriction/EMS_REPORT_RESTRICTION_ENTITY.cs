namespace EM.Entities
{
    using EM.Entities.Companies;
    using EM.Entities.Users;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EMS_REPORT_RESTRICTION_ENTITY")]
    public partial class EMS_REPORT_RESTRICTION_ENTITY
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EMS_REPORT_RESTRICTION_ENTITY()
        {
            EMS_REPORT_RESTRICTION_CATEGORY_VALUE = new HashSet<EMS_REPORT_RESTRICTION_CATEGORY_VALUE>();
            EMS_REPORT_RESTRICTION_USER_MAPPING = new HashSet<EMS_REPORT_RESTRICTION_USER_MAPPING>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal RESTRICTIONID { get; set; }

        [Required]
        [StringLength(50)]
        public string RESTRICTIONNAME { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(1)]
        public string ISDELETED { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_REPORT_RESTRICTION_CATEGORY_VALUE> EMS_REPORT_RESTRICTION_CATEGORY_VALUE { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_REPORT_RESTRICTION_USER_MAPPING> EMS_REPORT_RESTRICTION_USER_MAPPING { get; set; }
    }
}
