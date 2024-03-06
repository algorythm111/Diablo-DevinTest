using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;
using EM.Entities.Securities;

namespace EM.Entities.ESPP
{
    [Table("ESPP_DISPOSITIONS")]
    public partial class ESPP_DISPOSITIONS
    {
        public ESPP_DISPOSITIONS()
        {
            ESPP_SALE_DISP_PURCH_LOT = new HashSet<ESPP_SALE_DISP_PURCH_LOT>();
        }

        [Key]
        public decimal DISPOSITIONID { get; set; }

        public decimal EQUITYHOLDERID { get; set; }

        [StringLength(1)]
        public string DISPOSITIONTYPE { get; set; }

        public DateTime? DISPOSITIONDATE { get; set; }

        public decimal NRSHARES { get; set; }

        public decimal? SALEPRICE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? TAXABLEGAIN { get; set; }

        public decimal? TAXABLEINCOME { get; set; }

        [StringLength(10)]
        public string CLIENTDISPOSITIONID { get; set; }

        [StringLength(10)]
        public string CLIENTEMPLOYEETRANSACTIONID { get; set; }

        public decimal SEQUENCENR { get; set; }

        [StringLength(30)]
        public string DISPOSITIONNUMBER { get; set; }

        public decimal? SHIPPINGANDHANDLING { get; set; }

        public decimal? BROKERFEES { get; set; }

        public decimal? TRANSACTIONFEES { get; set; }

        public decimal? SECFEE { get; set; }

        public decimal? COMMISSION { get; set; }

        [StringLength(1)]
        public string FEESPAID { get; set; }

        public string DISPOSITIONCURRENCY { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual ICollection<ESPP_SALE_DISP_PURCH_LOT> ESPP_SALE_DISP_PURCH_LOT { get; set; }
    }
}
