using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.LongShares
{
    [Table("EMS_LONG_SHARES_SALE_LOT")]
    public partial class EMS_LONG_SHARES_SALE_LOT
    {
        [Key, Column(Order = 0)]
        public decimal? SALEID { get; set; }
        [Key, Column(Order = 1)]
        public decimal? LOTID { get; set; }
        public decimal? SHARES { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public virtual EMS_LONG_SHARES_SALE EMS_LONG_SHARES_SALE { get; set; }
        public virtual EMS_LONG_SHARES_LOT EMS_LONG_SHARES_LOT { get; set; }
    }
}
