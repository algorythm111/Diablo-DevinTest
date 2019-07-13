using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.LongShares
{
    [Table("EMS_LONG_SHARES_EVENT_ERROR")]
    public partial class EMS_LONG_SHARES_EVENT_ERROR
    {

        [Key]
        public decimal LSEVENTERRORID { get; set; }
        public decimal LOTID { get; set; }
        public decimal TRANSACTIONID { get; set; }
        public decimal ERRORCODE { get; set; }
        public string ERRORDESCRIPTION { get; set; }
        public DateTime? LOGDATE { get; set; }
        public virtual EMS_LONG_SHARES_LOT EMS_LONG_SHARES_LOT { get; set; }
        public virtual EMS_LONG_SHARES_TRANSACTION EMS_LONG_SHARES_TRANSACTION { get; set; }

    }
}
