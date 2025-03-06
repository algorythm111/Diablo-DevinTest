namespace EM.Entities.Features
{
    using EM.Entities.CustomImports;
    using EM.Entities.PartnerIntegration;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EMS_FEATURE")]
    public partial class EMS_FEATURE
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EMS_FEATURE()
        {
            EMS_FEATURE_COMPANY = new HashSet<EMS_FEATURE_COMPANY>();
            EMS_FEATURE_PARTNER = new HashSet<EMS_FEATURE_PARTNER>();
        }

        [Key]
        public decimal FEATUREID { get; set; }

        [Required]
        [StringLength(100)]
        public string FEATURECODE { get; set; }

        [StringLength(500)]
        public string DESCRIPTION { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_FEATURE_COMPANY> EMS_FEATURE_COMPANY { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_FEATURE_PARTNER> EMS_FEATURE_PARTNER { get; set; }
    }
}
