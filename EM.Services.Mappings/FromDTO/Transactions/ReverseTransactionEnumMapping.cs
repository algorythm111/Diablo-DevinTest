using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// string to enums for automapper
    /// </summary>
    public static class ReverseTransactionEnumMapping
    {
        /// <summary>
        /// Maps from DispositionSource
        /// </summary>
        /// <param name="dispositionSource"></param>
        /// <returns></returns>
        [Transaction]
        public static DispositionSource MapDispositionSource(string dispositionSource)
        {
            return dispositionSource.GetValueFromDescription<DispositionSource>();
        }

        /// <summary>
        /// Maps from TransactionType
        /// </summary>
        /// <param name="transType"></param>
        /// <returns></returns>
        [Transaction]
        public static TransactionType MapTransactionType(string transType)
        {
            return transType.GetValueFromDescription<TransactionType>();
        }

        /// <summary>
        /// Maps from TaxEventType
        /// </summary>
        /// <param name="taxEventType"></param>
        /// <returns></returns>
        [Transaction]
        public static TaxEventType MapTaxEventType(string taxEventType)
        {
            return taxEventType.GetValueFromDescription<TaxEventType>();
        }

        /// <summary>
        /// Maps from OrderActionType
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static OrderActionType? MapOrderActionType(string code)
        {
            if (!string.IsNullOrEmpty(code)) return code.GetValueFromDescription<OrderActionType>();
            return null;
        }

        /// <summary>
        /// Maps from OrderStatus
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static OrderStatus MapOrderStatus(string code)
        {
            return code.GetValueFromDescription<OrderStatus>();
        }

        /// <summary>
        /// Maps from OrderCancellationReason
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static OrderCancellationReason? MapOrderCancellationReason(string code)
        {
            if (!string.IsNullOrEmpty(code)) return code.GetValueFromDescription<OrderCancellationReason>();
            return null;
        }

        /// <summary>
        /// Maps from ExerciseStatus
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static ExerciseStatus MapExerciseStatus(string code)
        {
            return code.GetValueFromDescription<ExerciseStatus>();
        }

        /// <summary>
        /// Maps from CommissionBasis
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static CommissionBasis MapCommissionBasis(string code)
        {
            return code.GetValueFromDescription<CommissionBasis>();
        }

        /// <summary>
        /// Maps from StockSwapMethod
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static StockSwapMethod MapStockSwapMethod(string code)
        {
            return code.GetValueFromDescription<StockSwapMethod>();
        }

        /// <summary>
        /// Maps from ExerciseCancellationReason
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static ExerciseCancellationReason MapCancellationReason(string code)
        {
            return code.GetValueFromDescription<ExerciseCancellationReason>();
        }

        /// <summary>
        /// Maps from Warrant Status
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static WarrantStatus? MapWarrantStatus(string code)
        {
            if (!string.IsNullOrEmpty(code))
            {
                return code.GetValueFromDescription<WarrantStatus>();
            }
            return null;
        }

        /// <summary>
        /// Maps from Order Type
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Transaction]
        public static OrderType MapOrderType(string code)
        {
            return code.GetValueFromDescription<OrderType>();
        }

    }
}