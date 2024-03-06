using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPDispositionRaw
    {
        public decimal? BROKERFEES { get; set; }
        public decimal? COMMISSION { get; set; }
        public DateTime? DISPOSITIONDATE { get; set; }
        public decimal DISPOSITIONID { get; set; }
        public string DISPOSITIONNUMBER { get; set; }
        public string DISPOSITIONTYPE { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public string FEESPAID { get; set; }
        public decimal NRSHARES { get; set; }
        public decimal? SALEPRICE { get; set; }
        public decimal? SECFEE { get; set; }
        public decimal SEQUENCENR { get; set; }
        public decimal? SHIPPINGANDHANDLING { get; set; }
        public decimal? TRANSACTIONFEES { get; set; }
#nullable enable
        public string? DISPOSITIONCURRENCY { get; set; }
#nullable disable
    }
}
