using EM.BusinessLogic.FIXServiceReference;
using EM.BusinessLogic.Transactions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Orders
{
    public class FixOrder
    {
        public decimal FIXORDERID { get; set; }
        public decimal? ORDERID { get; set; }
        public decimal? BROKERID { get; set; }
        public string SESSIONID { get; set; }
        public decimal? ORIGINALFIXORDERID { get; set; }
        public decimal? PARTIALFILLFIRSTFIXORDERID { get; set; }

        public FixOrderStatus STATUS { get; set; }
        public FixMessageType FIXMESSAGETYPE { get; set; }
        public FixOrderType ORDERTYPE { get; set; }
        public FixSide SIDE { get; set; }
        public string TICKERSYMBOL { get; set; }
        public DateTime? TRANSACTIONDATETIME { get; set; }
        public string TRANSACTIONID { get; set; }
        public string TRANSACTIONTYPEID { get; set; }
        public decimal SHAREQUANTITY { get; set; }
        public decimal PARTIALFILLEDQUANTITY { get; set; }
        public decimal FILLEDQUANTITY { get; set; }
        public DateTime LASTMODDATETIME { get; set; }

        public decimal? PRICE { get; set; }
        public string ACCOUNTNUMBER { get; set; }
        public string ACTION { get; set; }
        public string BROKERNAME { get; set; }
        public decimal? COMPANYID { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public string BROKERSTATUS { get; set; }
        public string STATUSMESSAGE { get; set; }
    }
}
