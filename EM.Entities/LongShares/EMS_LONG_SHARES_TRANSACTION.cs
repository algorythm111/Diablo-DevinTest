using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Exercises;

namespace EM.Entities.LongShares
{
    [Table("EMS_LONG_SHARES_TRANSACTION")]
    public partial class EMS_LONG_SHARES_TRANSACTION
    {
        public EMS_LONG_SHARES_TRANSACTION()
        {
        }

        [Key]
        public decimal TRANSACTIONID { get; set; }
        public DateTime? TRANSACTIONDATE { get; set; }
        public decimal? LOTID { get; set; }
        public decimal? FIXORDERID { get; set; }
        public string TRANSACTIONTYPE { get; set; }
        public decimal? TRANSACTIONSHARES { get; set; }
        public decimal? MARKETPRICE { get; set; }
        public string STATUS { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public decimal? REQUESTTRANSACTIONID { get; set; }        
        public virtual EMS_LONG_SHARES_LOT EMS_LONG_SHARES_LOT { get; set; }
        public virtual EMS_FIX_ORDER EMS_FIX_ORDER { get; set; }
    }
}
