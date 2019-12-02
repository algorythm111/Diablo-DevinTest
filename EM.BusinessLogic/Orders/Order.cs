using EM.BusinessLogic.Transactions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Orders
{
    public class Order
    {
        public decimal ORDERID { get; set; }

        public ExerciseCancellationReason? CANCELLATIONREASON { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public OrderStatus STATUS { get; set; }
        public decimal? BROKERID { get; set; }
        public decimal COMPANYID { get; set; }

        public FixOrder FIXORDER { get; set; }
        public string STATUSMESSAGE { get; set; }
        public OrderActionType ACTION { get; set; }
        public DateTime ORDEREXPIRATIONDATE { get; set; }
        public decimal? REQUESTEDLIMITPRICE { get; set; }

        public decimal ORDSEQUENCENO { get; set; }
        public decimal ORDERTYPEID { get; set; }
        public OrderTransactionTypeCode TRANSACTIONTYPECODE { get; set; }
        public bool CANCELREJECTED { get; set; }
        public string ACCOUNTNUMBER { get; set; }
        public decimal? ADVISORID { get; set; }
        public DateTime CREATEDATETIME { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public decimal REQUESTEDSHAREQUANTITY { get; set; }
        public decimal SECURITYID { get; set; }
        public string TICKERSYMBOL { get; set; }
        public decimal? FIXORDERID { get; set; }
    }
}
