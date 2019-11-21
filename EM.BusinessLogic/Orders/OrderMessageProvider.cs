using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Orders
{
    public static class OrderMessageProvider
    {
        // error codes
        public const string OrderNotFound = "OrderNotFound";
        public const string OrderCannotBeCanceled = "OrderCannotBeCanceled";
        public const string NotALimitOrder = "NotALimitOrder";
        public const string OrderLimitCannotBeChanged = "OrderLimitCannotBeChanged";

        public const string InvalidRole = "InvalidRole";
        public const string NoFixResponse = "NoFixResponse";
        public const string OrderStatusNotCancellable = "OrderStatusNotCancellable";
        public const string OrderExpired = "OrderExpired";
        public const string InvalidOrderType = "InvalidOrderType";
        public const string FIXOrderNotFound = "FIXOrderNotFound";
    }
}
