namespace EM.Entities.Features
{
    using EM.Entities.PartnerIntegration;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EMS_FEATURE_PARTNER_ISSUER")]
    public partial class EMS_FEATURE_PARTNER_ISSUER
    {
        [Key, Column(Order = 0)]
        public decimal FEATUREID { get; set; }

        [Key, Column(Order = 1)]
        public decimal PARTNERID { get; set; }

        [Key, Column(Order = 2)]
        public decimal COMPANYID { get; set; }

        [StringLength(1)]
        public string ENABLED { get; set; }

        [ForeignKey("FEATUREID,PARTNERID")]
        public virtual EMS_FEATURE_PARTNER EMS_FEATURE_PARTNER { get; set; }

        [ForeignKey("PARTNERID,COMPANYID")]
        public virtual PARTINT_ISSUER PARTINT_ISSUER { get; set; }
    }
}
