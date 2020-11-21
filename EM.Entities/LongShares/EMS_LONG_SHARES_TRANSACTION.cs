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
        { }

        [Key]
        public decimal TRANSACTIONID { get; set; }
        public string TRANSACTIONTYPE { get; set; }
        public decimal? ORDERID { get; set; }
        public decimal LOTID { get; set; }
        public string STATUS { get; set; }
        public decimal SHARESREQUESTED { get; set; }
        public decimal? SHARESFILLED { get; set; }
        public decimal? SALEPRICE { get; set; }
        public DateTime DATETIMECREATED { get; set; }
        public DateTime? FULFILLDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public string DDCHECKED { get; set; }
        public virtual EMS_LONG_SHARES_LOT EMS_LONG_SHARES_LOT { get; set; }
        public virtual EMS_ORDER EMS_ORDER { get; set; }
    }
}
