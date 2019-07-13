using EM.Entities.Companies;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.PartnerIntegration
{
    [Table("PARTINT_ISSUER")]
    public partial class PARTINT_ISSUER
    {
        public PARTINT_ISSUER() { }

        [Key, Column(Order = 0)]
        public decimal PARTNERID { get; set; }

        [Key, Column(Order = 1)]
        public decimal COMPANYID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual PARTINT_PARTNER PARTINT_PARTNER { get; set; }
    }
}
