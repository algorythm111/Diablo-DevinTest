using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Accounting
{
    [Table("EMS_RECHARGE_EXER_MARKET_VAL")]
    public partial class EMS_RECHARGE_EXER_MARKET_VAL
    {
        [Key]
        public decimal EXERMKTVALUEID { get; set; }

        [Required]
        [StringLength(3)]
        public string COUNTRYCODE { get; set; }

        public DateTime EFFECTIVEDATE { get; set; }

        public decimal? EXERMARKETVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal COMPANYID { get; set; }
    }
}
