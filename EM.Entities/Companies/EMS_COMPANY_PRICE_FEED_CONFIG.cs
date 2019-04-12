using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_PRICE_FEED_CONFIG")]
    public partial class EMS_COMPANY_PRICE_FEED_CONFIG
    {
        [Key]
        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(1)]
        public string PRICEFEEDACTIVE { get; set; }

        [Required]
        [StringLength(1)]
        public string EXCHANGERATEFEEDACTIVE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
