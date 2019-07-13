namespace EM.Entities.PartnerIntegration
{
    using EM.Entities.Companies;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PARTINT_PARTNER")]
    public partial class PARTINT_PARTNER
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PARTINT_PARTNER()
        {
            PARTINT_DICTIONARY_KEY = new HashSet<PARTINT_DICTIONARY_KEY>();
            PARTINT_ISSUER = new HashSet<PARTINT_ISSUER>();
        }

        [Key]
        public decimal PARTNERID { get; set; }

        public decimal COMPANYID { get; set; }

        [StringLength(50)]
        public string APICLIENTID { get; set; }

        public decimal? USERID { get; set; }

        public decimal? DEFAULTADVISORID { get; set; }

        public decimal? SSOPROVIDERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PARTINT_DICTIONARY_KEY> PARTINT_DICTIONARY_KEY { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [InverseProperty("PARTINT_PARTNER")]
        public virtual ICollection<PARTINT_ISSUER> PARTINT_ISSUER { get; set; }
    }
}
