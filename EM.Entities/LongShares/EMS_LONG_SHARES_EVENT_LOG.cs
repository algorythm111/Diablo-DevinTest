using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.LongShares
{
    [Table("EMS_LONG_SHARES_EVENT_LOG")]
    public partial class EMS_LONG_SHARES_EVENT_LOG
    {
        public EMS_LONG_SHARES_EVENT_LOG()
        {
        }

        [Key]
        public decimal EVENTID { get; set; }
        public DateTime EVENTDATE { get; set; }
        public string EVENTTYPE { get; set; }
        public string EVENTSTATUS { get; set; }
        public decimal LOTID { get; set; }
        public decimal DEPOSITID { get; set; }
        public decimal NUMBEROFSHARES { get; set; }
        public DateTime? DATEACQUIRED { get; set; }
        public decimal TAXFUNDAMOUNT { get; set; }
        public decimal EXERCISEFUNDAMOUNT { get; set; }        
        public int UPDATETYPE { get; set; }
        public decimal? ORDERID { get; set; }
        public decimal SHARESSOLD { get; set; }
        public decimal SALEPRICE { get; set; }
        public decimal REMAININGTOBESOLD { get; set; }
        public DateTime? TRANSFERDATETIME { get; set; }
        public decimal SHARESTRANSFERRED { get; set; }
        public decimal COSTBASIS { get; set; }
        public decimal RETRYCOUNT { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public string TAXSOURCE { get; set; }
        public string PURCHASESOURCE { get; set; }
        public string SALEAMOUNTUNITS { get; set; }
        public decimal SALEAMOUNT { get; set; }
        public decimal? TRANSACTIONID { get; set; }
        public virtual EMS_LONG_SHARES_LOT EMS_LONG_SHARES_LOT { get; set; }
        public virtual EMS_LONG_SHARES_TRANSACTION EMS_LONG_SHARES_TRANSACTION { get; set; }
    }
}
