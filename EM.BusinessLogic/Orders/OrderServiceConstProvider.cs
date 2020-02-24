using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Orders
{
    public static class OrderServiceConstProvider
    {
        // "magic" values
        public const int SystemCancelUserId = -121;

        // error codes
        public const string OrderNotFound = "OrderNotFound";
        public const string OrderCannotBeCanceled = "OrderCannotBeCanceled";
        public const string NotALimitOrder = "NotALimitOrder";
        public const string OrderLimitCannotBeChanged = "OrderLimitCannotBeChanged";
        public const string InvalidRole = "InvalidRole";
        public const string NoFixResponse = "NoFixResponse";
        public const string OrderExpired = "OrderExpired";
        public const string InvalidOrderType = "InvalidOrderType";
        public const string FIXOrderNotFound = "FIXOrderNotFound";
        public const string InvalidFixRequest = "InvalidFixRequest";
        public const string FixError = "FixError";
        public const string OrderTypeNotSupported = "OrderTypeNotSupported";
        public const string PartiallyFilledOrder = "PartiallyFilledOrder";

        public const string OrderStatusNotCancellable = "OrderStatusNotCancellable";
        public const string LimitPriceChangeNotAllowed = "LimitPriceChangeNotAllowed";
        public const string OrderStatusLimitPriceChangeNotAllowed = "OrderStatusLimitPriceChangeNotAllowed";
        public const string InvalidNewLimitPriceRequested = "InvalidNewLimitPriceRequested";
        public const string LimitPriceChangeFixError = "LimitPriceChangeFixError";
        public const string NewLimitPriceTickSizeError = "NewLimitPriceTickSizeError";
        public const string MaxShareAmountExceeded = "MaxShareAmountExceeded";
        public const string MaxDollarAmountExceeded = "MaxDollarAmountExceeded";
    }
}
