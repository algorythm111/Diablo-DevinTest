using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_STOCK_EXCHANGE_TICKERS")]
    public partial class EMS_STOCK_EXCHANGE_TICKERS
    {
        public EMS_STOCK_EXCHANGE_TICKERS()
        {
        }

        [Key]
        public decimal STOCKEXCHANGETICKERID { get; set; }

        [StringLength(20)]
        public string XIEXCHANGEID { get; set; }

        [StringLength(50)]
        public string TICKERSYMBOL { get; set; }

        [StringLength(250)]
        public string SECURITYNAME { get; set; }

        [StringLength(10)]
        public string CURRENCY { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual EMS_STOCK_EXCHANGE EMS_STOCK_EXCHANGE { get; set; }
    }
}
