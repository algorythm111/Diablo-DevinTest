using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEmployeeTransactionRaw
    {
        public decimal? CHILDPURCHASEID { get; set; }
        public string CLIENTEMPLOYEETRANSACTIONID { get; set; }
        public string CONTRIBUTIONTYPE { get; set; }
        public string DESCRIPTION { get; set; }
        public decimal EMPLOYEETRANSACTIONID { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal? EXCHANGERATE { get; set; }
        public decimal? PURCHASEID { get; set; }
        public decimal? PURCHASEPERIODID { get; set; }
        public decimal? PURCHASEPRICE { get; set; }
        public decimal? PURCHASESEQNR { get; set; }
        public decimal? TRANSACTIONAMOUNTFOREIGN { get; set; }
        public decimal TRANSACTIONAMOUNTUS { get; set; }
        public DateTime TRANSACTIONDATE { get; set; }
        public decimal? TRANSACTIONSHARES { get; set; }
        public string TRANSACTIONTYPECODE { get; set; }
    }
}
