using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_CURRENCY")]
    public partial class EMS_COMPANY_CURRENCY
    {
        [Key]
        [Column(Order = 0)]
        [ForeignKey("BS__EMS_COMPANY")]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3)]
        public string ISOCURRENCYSYMBOL { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
