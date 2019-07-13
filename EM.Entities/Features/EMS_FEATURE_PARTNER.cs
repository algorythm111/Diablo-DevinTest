namespace EM.Entities.Features
{
    using EM.Entities.PartnerIntegration;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EMS_FEATURE_PARTNER")]
    public partial class EMS_FEATURE_PARTNER
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EMS_FEATURE_PARTNER()
        {
            EMS_FEATURE_PARTNER_ISSUER = new HashSet<EMS_FEATURE_PARTNER_ISSUER>();
        }

        [Key, Column(Order = 0)]
        public decimal FEATUREID { get; set; }

        [Key, Column(Order = 1)]
        public decimal PARTNERID { get; set; }

        [StringLength(1)]
        public string ENABLED { get; set; }

        public virtual EMS_FEATURE EMS_FEATURE { get; set; }

        public virtual PARTINT_PARTNER PARTINT_PARTNER { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [InverseProperty("EMS_FEATURE_PARTNER")] 
        public virtual ICollection<EMS_FEATURE_PARTNER_ISSUER> EMS_FEATURE_PARTNER_ISSUER { get; set; }
    }
}
