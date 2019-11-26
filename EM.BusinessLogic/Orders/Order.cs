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
    }
}
