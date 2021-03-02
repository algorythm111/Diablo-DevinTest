using EM.Entities.Companies;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.LongShares
{
    public partial class EMS_LONG_SHARES_RS_SALE_INT_BATCH
    {
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }
        public decimal COMPANYID { get; set; }
        public decimal LOTID { get; set; }
        public DateTime CREATEDATE { get; set; }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual EMS_LONG_SHARES_LOT EMS_LONG_SHARES_LOT { get; set; }
    }
}
