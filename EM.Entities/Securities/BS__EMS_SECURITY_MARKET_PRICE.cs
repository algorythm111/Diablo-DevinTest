using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_SECURITY_MARKET_PRICE")]
    public partial class BS__EMS_SECURITY_MARKET_PRICE
    {
        [Key]
        [Column(Order = 0)]
        public decimal SECURITYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime PRICEDATE { get; set; }

        public decimal? MARKETPRICE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? HIGHPRICE { get; set; }

        public decimal? LOWPRICE { get; set; }

        public decimal? CLOSEPRICE { get; set; }

        public decimal? SPECIALPRICE { get; set; }

        public string ISHIGHPRICEMANUALLYUPDATED { get; set; }

        public string ISLOWPRICEMANUALLYUPDATED { get; set; }

        public string ISCLOSEPRICEMANUALLYUPDATED { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
