using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Helpers;
using System;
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

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTransactionTypeToEnumTest()
        {
            var translator = new TransactionEnumTranslator();

            // Valid translations with useOracleCode = true
            Assert.Equal(TransactionType.OptionExercise, translator.TranslateTransactionType("OptionExercise", true));
            Assert.Equal(TransactionType.OptionGrant, translator.TranslateTransactionType("OptionGrant", true));
            Assert.Equal(TransactionType.FullRSTax, translator.TranslateTransactionType("FullRSTax", true));
            Assert.Equal(TransactionType.RSTaxAtDeferral, translator.TranslateTransactionType("RSTaxAtDeferral", true));
            Assert.Equal(TransactionType.RSTaxAtRelease, translator.TranslateTransactionType("RSTaxAtRelease", true));
            Assert.Equal(TransactionType.OptionExerciseSDS, translator.TranslateTransactionType("OptionExerciseSDS", true));
            Assert.Equal(TransactionType.PerfPayment, translator.TranslateTransactionType("PerfPayment", true));
            Assert.Equal(TransactionType.ISOExerciseNQSO, translator.TranslateTransactionType("ISOExerciseNQSO", true));
            Assert.Equal(TransactionType.ISOExerciseSDS, translator.TranslateTransactionType("ISOExerciseSDS", true));
            Assert.Equal(TransactionType._83bElection, translator.TranslateTransactionType("83bElection", true));
            Assert.Equal(TransactionType.CRSUPayout, translator.TranslateTransactionType("CRSUPayout", true));
            Assert.Equal(TransactionType.CPSUPayout, translator.TranslateTransactionType("CPSUPayout", true));
            Assert.Equal(TransactionType.DividendTaxedAsDividend, translator.TranslateTransactionType("DividendTaxedAsDividend", true));
            Assert.Equal(TransactionType.DividendTaxedAsOI, translator.TranslateTransactionType("DividendTaxedAsOI", true));
            Assert.Equal(TransactionType.RSUREDate, translator.TranslateTransactionType("RSUREDate", true));
            Assert.Equal(TransactionType.RSUREVestWRel, translator.TranslateTransactionType("RSUREVestWRel", true));
            Assert.Equal(TransactionType.RSUREVestWDef, translator.TranslateTransactionType("RSUREVestWDef", true));
            Assert.Equal(TransactionType.RSAREDate, translator.TranslateTransactionType("RSAREDate", true));
            Assert.Equal(TransactionType.RSAREVestWRel, translator.TranslateTransactionType("RSAREVestWRel", true));
            Assert.Equal(TransactionType.RSAREVestWDef, translator.TranslateTransactionType("RSAREVestWDef", true));
            Assert.Equal(TransactionType.LongSharesSale, translator.TranslateTransactionType("LongSharesSale", true));
            Assert.Equal(TransactionType.PIURepurchase, translator.TranslateTransactionType("PIU Repurchase", true));
            Assert.Equal(TransactionType.VR83b, translator.TranslateTransactionType("VR83b", true));

            // Valid translations with useOracleCode = false
            Assert.Equal(TransactionType.OptionExercise, translator.TranslateTransactionType("Stock Option Exercise", false));
            Assert.Equal(TransactionType.OptionGrant, translator.TranslateTransactionType("Stock Option Grant", false));
            Assert.Equal(TransactionType.FullRSTax, translator.TranslateTransactionType("Normal Vesting w/ Release", false));
            Assert.Equal(TransactionType.RSTaxAtDeferral, translator.TranslateTransactionType("Vesting w/ Deferral", false));
            Assert.Equal(TransactionType.RSTaxAtRelease, translator.TranslateTransactionType("Deferred Release", false));
            Assert.Equal(TransactionType.OptionExerciseSDS, translator.TranslateTransactionType("Stock Option Exercise - Same Day Sale", false));
            Assert.Equal(TransactionType.PerfPayment, translator.TranslateTransactionType("PSU Performance Payment", false));
            Assert.Equal(TransactionType.ISOExerciseNQSO, translator.TranslateTransactionType("ISO Exercise - Taxed as NQSO", false));
            Assert.Equal(TransactionType.ISOExerciseSDS, translator.TranslateTransactionType("ISO Exercise - Disqualifying Disposition", false));
            Assert.Equal(TransactionType._83bElection, translator.TranslateTransactionType("RSA, PSS, RSP 83(b) Election", false));
            Assert.Equal(TransactionType.CRSUPayout, translator.TranslateTransactionType("Cash Payout Time Based", false));
            Assert.Equal(TransactionType.CPSUPayout, translator.TranslateTransactionType("Cash Payout Performance Based", false));
            Assert.Equal(TransactionType.DividendTaxedAsDividend, translator.TranslateTransactionType("Dividend Payout - DIVI", false));
            Assert.Equal(TransactionType.DividendTaxedAsOI, translator.TranslateTransactionType("Dividend Payout - OI", false));
            Assert.Equal(TransactionType.RSUREDate, translator.TranslateTransactionType("RSU/ DSU -  Retirement Eligibility Date", false));
            Assert.Equal(TransactionType.RSUREVestWRel, translator.TranslateTransactionType("RSU/ DSU - Vest w/Release after Retirement Eligibility Date", false));
            Assert.Equal(TransactionType.RSUREVestWDef, translator.TranslateTransactionType("RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date", false));
            Assert.Equal(TransactionType.RSAREDate, translator.TranslateTransactionType("RSA - Retirement Eligibility Date", false));
            Assert.Equal(TransactionType.RSAREVestWRel, translator.TranslateTransactionType("RSA - Vest w/Release after Retirement Eligibility Date", false));
            Assert.Equal(TransactionType.RSAREVestWDef, translator.TranslateTransactionType("RSA - Vest w/Deferral after Retirement Eligibility Date", false));
            Assert.Equal(TransactionType.LongSharesSale, translator.TranslateTransactionType("Long Share Sales", false));
            Assert.Equal(TransactionType.PIURepurchase, translator.TranslateTransactionType("PIU Repurchase", false));
            Assert.Equal(TransactionType.VR83b, translator.TranslateTransactionType("Vest with Release after 83b", false));

            // Invalid translation
            var exception = Assert.Throws<ArgumentException>(() => translator.TranslateTransactionType("InvalidCode", true));
            Assert.Equal("Cannot translate InvalidCode to a TaxEventType enum", exception.Message);

            exception = Assert.Throws<ArgumentException>(() => translator.TranslateTransactionType("InvalidCode", false));
            Assert.Equal("Cannot translate InvalidCode to a TaxEventType enum", exception.Message);
        }
    }
}
