using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_STOCK_EXCHANGE")]
    public partial class EMS_STOCK_EXCHANGE
    {
        public EMS_STOCK_EXCHANGE()
        {
            EMS_EXCHANGE_HOLIDAY = new HashSet<EMS_EXCHANGE_HOLIDAY>();
            EMS_FIX_BROKER_SESSION = new HashSet<EMS_FIX_BROKER_SESSION>();
            EMS_STOCK_EXCHANGE_TICKERS = new HashSet<EMS_STOCK_EXCHANGE_TICKERS>();
        }

        [StringLength(10)]
        public string EXCHANGEID { get; set; }

        public DateTime MARKETOPENTIME { get; set; }

        public DateTime MARKETCLOSETIME { get; set; }

        [Required]
        [StringLength(10)]
        public string MARKETTIMEZONE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [Key]
        [StringLength(20)]
        public string XIEXCHANGEID { get; set; }

        [StringLength(500)]
        public string NAME { get; set; }

        [StringLength(1)]
        public string USAEXCHANGEFLAG { get; set; }

        public decimal SORTORDER { get; set; }

        public virtual ICollection<EMS_EXCHANGE_HOLIDAY> EMS_EXCHANGE_HOLIDAY { get; set; }

        public virtual ICollection<EMS_FIX_BROKER_SESSION> EMS_FIX_BROKER_SESSION { get; set; }

        public virtual ICollection<EMS_STOCK_EXCHANGE_TICKERS> EMS_STOCK_EXCHANGE_TICKERS { get; set; }

    }
}
