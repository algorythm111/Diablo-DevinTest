using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Lookups
{
    [Table("EMS_CURRENCY_EXCHANGE_RATE")]
    public partial class EMS_CURRENCY_EXCHANGE_RATE
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3)]
        public string COUNTRYCODE { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime ASOFDATE { get; set; }

        public decimal EXCHANGERATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }
    }
}