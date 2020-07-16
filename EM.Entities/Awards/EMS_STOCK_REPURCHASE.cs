using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_STOCK_REPURCHASE")]
    public partial class EMS_STOCK_REPURCHASE
    {
        [Key]
        public decimal ID { get; set; }
        public decimal RSAWARDID { get; set; }
        public DateTime? ASOFDATE { get; set; }
        public DateTime? REPURCHASEDATE { get; set; }
        public decimal? SHARESREPURCHASED { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public DateTime? VESTDATE { get; set; }
        public decimal? REPURCHASEPRICE { get; set; }
        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}