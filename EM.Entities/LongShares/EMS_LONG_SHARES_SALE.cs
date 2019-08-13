using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Exercises;

namespace EM.Entities.LongShares
{
    [Table("EMS_LONG_SHARES_SALE")]
    public partial class EMS_LONG_SHARES_SALE
    {
        [Key]
        public decimal SALEID { get; set; }
        public DateTime? ORDERDATE { get; set; }
        public decimal? FIXORDERID { get; set; }
        public DateTime? FULFILLDATE { get; set; }
        public decimal? SHARESSOLD { get; set; }
        public decimal? SALEPRICE { get; set; }
        public string STATUS { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public virtual EMS_FIX_ORDER EMS_FIX_ORDER { get; set; }
        public virtual ICollection<EMS_LONG_SHARES_SALE_LOT> EMS_LONG_SHARES_SALE_LOT { get; set; }

    }
}
