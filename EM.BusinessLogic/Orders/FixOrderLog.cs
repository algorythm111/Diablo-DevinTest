using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.FIXServiceReference;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Orders
{
    public class FixOrderLog
    {
        public string ACCOUNTNUMBER { get; set; }
        public string ACTION { get; set; }
        public decimal? BROKERID { get; set; }
        public string BROKERNAME { get; set; }
        public decimal? COMPANYID { get; set; }
        public FixMessageType FIXMESSAGETYPE { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public FixOrderType ORDERTYPE { get; set; }
        public decimal? ORIGINALFIXORDERID { get; set; }
        public decimal PARTIALFILLEDQUANTITY { get; set; }
        public decimal? PARTIALFILLFIRSTFIXORDERID { get; set; }
        public decimal? PRICE { get; set; }
        public string SESSIONID { get; set; }
        public decimal SHAREQUANTITY { get; set; }
        public FixSide SIDE { get; set; }
        public FixOrderStatus STATUS { get; set; }
        public string TICKERSYMBOL { get; set; }
        public DateTime TIMESTAMP { get; set; }
        public DateTime? TRANSACTIONDATETIME { get; set; }
        public string TRANSACTIONID { get; set; }
        public string TRANSACTIONTYPEID { get; set; }
        public decimal FIXORDERID { get; set; }
        public decimal SEQUENCENUMBER { get; set; }
    }
}
