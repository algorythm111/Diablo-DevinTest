using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class TransactionEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateOrderStatusToEnumTest()
        {
            var translator = new TransactionEnumTranslator();

            var code = "Pending";
            var result = translator.TranslateOrderStatus(code);
            Assert.Equal(OrderStatus.Pending, result);

            code = "Cancelled";
            result = translator.TranslateOrderStatus(code);
            Assert.Equal(OrderStatus.Cancelled, result);

            code = "Errored Out";
            result = translator.TranslateOrderStatus(code);
            Assert.Equal(OrderStatus.ErroredOut, result);

            code = "Filled";
            result = translator.TranslateOrderStatus(code);
            Assert.Equal(OrderStatus.Filled, result);

            code = "Partial Fill";
            result = translator.TranslateOrderStatus(code);
            Assert.Equal(OrderStatus.PartialFill, result);

            code = "Busted";
            result = translator.TranslateOrderStatus(code);
            Assert.Equal(OrderStatus.Busted, result);

            code = "Pending Cancellation";
            result = translator.TranslateOrderStatus(code);
            Assert.Equal(OrderStatus.PendingCancellation, result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateOrderStatusFromEnumTest()
        {
            var translator = new TransactionEnumTranslator();

            var code = OrderStatus.Pending;
            var result = translator.TranslateOrderStatus(code);
            Assert.Equal("Pending", result);

            code = OrderStatus.Cancelled;
            result = translator.TranslateOrderStatus(code);
            Assert.Equal("Cancelled", result);

            code = OrderStatus.ErroredOut;
            result = translator.TranslateOrderStatus(code);
            Assert.Equal("Errored Out", result);

            code = OrderStatus.Filled;
            result = translator.TranslateOrderStatus(code);
            Assert.Equal("Filled", result);

            code = OrderStatus.PartialFill;
            result = translator.TranslateOrderStatus(code);
            Assert.Equal("Partial Fill", result);

            code = OrderStatus.Busted;
            result = translator.TranslateOrderStatus(code);
            Assert.Equal("Busted", result);

            code = OrderStatus.PendingCancellation;
            result = translator.TranslateOrderStatus(code);
            Assert.Equal("Pending Cancellation", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateOrderActionTypeToEnumTest()
        {
            var translator = new TransactionEnumTranslator();

            var code = "Market";
            var result = translator.TranslateOrderActionType(code);
            Assert.Equal(OrderActionType.Market, result);

            code = "Good Until Cancel";
            result = translator.TranslateOrderActionType(code);
            Assert.Equal(OrderActionType.GoodTillCancelled, result);

            code = "Day Limit";
            result = translator.TranslateOrderActionType(code);
            Assert.Equal(OrderActionType.DayLimit, result);

            code = "Non-Market Sale";
            result = translator.TranslateOrderActionType(code);
            Assert.Equal(OrderActionType.NonMarketSale, result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateOrderActionTypeFromEnumTest()
        {
            var translator = new TransactionEnumTranslator();

            var code = OrderActionType.Market;
            var result = translator.TranslateOrderActionType(code);
            Assert.Equal("Market", result);

            code = OrderActionType.GoodTillCancelled;
            result = translator.TranslateOrderActionType(code);
            Assert.Equal("Good Until Cancel", result);

            code = OrderActionType.DayLimit;
            result = translator.TranslateOrderActionType(code);
            Assert.Equal("Day Limit", result);

            code = OrderActionType.NonMarketSale;
            result = translator.TranslateOrderActionType(code);
            Assert.Equal("Non-Market Sale", result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateOrderCancellationReasonToEnumTest()
        {
            var translator = new TransactionEnumTranslator();

            var code = "User Cancelled Order";
            var result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.UserCancelledOrder, result);

            code = "Blackout Period";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.BlackoutPeriod, result);

            code = "Grant Expired";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.GrantExpired, result);

            code = "Exercise Not Approved";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.ExerciseNotApproved, result);

            code = "Grant Cancelled by User";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.GrantCancelledByUser, result);

            code = "Vesting Schedule Modified";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.VestingScheduleModified, result);

            code = "Busted Trade";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.BustedTrade, result);

            code = "Grant Deleted";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.GrantDeleted, result);

            code = "Cancelled due to exercise deleted";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.CancelledDueToExerciseDeleted, result);

            code = "Order Expired";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.OrderExpired, result);

            code = "System Error";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.SystemError, result);

            code = "SOA Cancelled Order";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.SOACancelledOrder, result);

            code = "Advisor Cancelled Order";
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal(OrderCancellationReason.AdvisorCancelledOrder, result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateOrderCancellationReasonFromEnumTest()
        {
            var translator = new TransactionEnumTranslator();

            var code = OrderCancellationReason.UserCancelledOrder;
            var result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("User Cancelled Order", result);

            code = OrderCancellationReason.BlackoutPeriod;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Blackout Period", result);

            code = OrderCancellationReason.GrantExpired;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Grant Expired", result);

            code = OrderCancellationReason.ExerciseNotApproved;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Exercise Not Approved", result);

            code = OrderCancellationReason.GrantCancelledByUser;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Grant Cancelled by User", result);

            code = OrderCancellationReason.VestingScheduleModified;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Vesting Schedule Modified", result);

            code = OrderCancellationReason.BustedTrade;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Busted Trade", result);

            code = OrderCancellationReason.GrantDeleted;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Grant Deleted", result);

            code = OrderCancellationReason.CancelledDueToExerciseDeleted;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Cancelled due to exercise deleted", result);

            code = OrderCancellationReason.OrderExpired;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Order Expired", result);

            code = OrderCancellationReason.SystemError;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("System Error", result);

            code = OrderCancellationReason.SOACancelledOrder;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("SOA Cancelled Order", result);

            code = OrderCancellationReason.AdvisorCancelledOrder;
            result = translator.TranslateOrderCancellationReason(code);
            Assert.Equal("Advisor Cancelled Order", result);


        }
    }
}
