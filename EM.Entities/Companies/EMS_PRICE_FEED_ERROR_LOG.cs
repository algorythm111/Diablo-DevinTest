using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_PRICE_FEED_ERROR_LOG")]
    public partial class EMS_PRICE_FEED_ERROR_LOG
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal ERRORCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string FEEDTYPE { get; set; }

        [StringLength(10)]
        public string STOCKSYMBOLCURRENCYCODE { get; set; }

        [Required]
        [StringLength(4000)]
        public string DESCRIPTION { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
