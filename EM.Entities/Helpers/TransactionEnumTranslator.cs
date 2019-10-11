using System;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.Entities.Helpers
{
    public class TransactionEnumTranslator
    {
        public TransactionType TranslateTransactionType(string code, bool useOracleCode = false)
        {
            if (useOracleCode)
            {
                if (code.Trim() == "OptionExercise") return TransactionType.OptionExercise;
                if (code.Trim() == "OptionGrant") return TransactionType.OptionGrant;
                if (code.Trim() == "FullRSTax") return TransactionType.FullRSTax;
                if (code.Trim() == "RSTaxAtDeferral") return TransactionType.RSTaxAtDeferral;
                if (code.Trim() == "RSTaxAtRelease") return TransactionType.RSTaxAtRelease;
                if (code.Trim() == "OptionExerciseSDS") return TransactionType.OptionExerciseSDS;
                if (code.Trim() == "PerfPayment") return TransactionType.PerfPayment;
                if (code.Trim() == "ISOExerciseNQSO") return TransactionType.ISOExerciseNQSO;
                if (code.Trim() == "ISOExerciseSDS") return TransactionType.ISOExerciseSDS;
                if (code.Trim() == "83bElection") return TransactionType._83bElection;
                if (code.Trim() == "CRSUPayout") return TransactionType.CRSUPayout;
                if (code.Trim() == "CPSUPayout") return TransactionType.CPSUPayout;
                if (code.Trim() == "DividendTaxedAsDividend") return TransactionType.DividendTaxedAsDividend;
                if (code.Trim() == "DividendTaxedAsOI") return TransactionType.DividendTaxedAsOI;
                if (code.Trim() == "RSUREDate") return TransactionType.RSUREDate;
                if (code.Trim() == "RSUREVestWRel") return TransactionType.RSUREVestWRel;
                if (code.Trim() == "RSUREVestWDef") return TransactionType.RSUREVestWDef;
            }
            else
            {
                if (code.Trim() == "Stock Option Exercise") return TransactionType.OptionExercise;
                if (code.Trim() == "Stock Option Grant") return TransactionType.OptionGrant;
                if (code.Trim() == "Normal Vesting w/ Release") return TransactionType.FullRSTax;
                if (code.Trim() == "Vesting w/ Deferral") return TransactionType.RSTaxAtDeferral;
                if (code.Trim() == "Deferred Release") return TransactionType.RSTaxAtRelease;
                if (code.Trim() == "Stock Option Exercise - Same Day Sale") return TransactionType.OptionExerciseSDS;
                if (code.Trim() == "PSU Performance Payment") return TransactionType.PerfPayment;
                if (code.Trim() == "ISO Exercise - Taxed as NQSO") return TransactionType.ISOExerciseNQSO;
                if (code.Trim() == "ISO Exercise - Disqualifying Disposition") return TransactionType.ISOExerciseSDS;
                if (code.Trim() == "RSA, PSS, RSP 83(b) Election") return TransactionType._83bElection;
                if (code.Trim() == "CRSU - Normal Vesting w/ Payout") return TransactionType.CRSUPayout;
                if (code.Trim() == "CPSU - Normal Vesting w/ Payout") return TransactionType.CPSUPayout;
                if (code.Trim() == "Dividend Payout - DIVI") return TransactionType.DividendTaxedAsDividend;
                if (code.Trim() == "Dividend Payout - OI") return TransactionType.DividendTaxedAsOI;
                if (code.Trim() == "RSU/ DSU -  Retirement Eligibility Date") return TransactionType.RSUREDate;
                if (code.Trim() == "RSU/ DSU - Vest w/Release after Retirement Eligibility Date") return TransactionType.RSUREVestWRel;
                if (code.Trim() == "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date") return TransactionType.RSUREVestWDef;
            }
            
            throw new ArgumentException("Cannot translate " + code + " to a TaxEventType enum");
        }

        public string TranslateTransactionType(TransactionType code, bool useOracleCode = false, string oracleTable = "")
        {
            if (useOracleCode)
            {
                if (code == TransactionType.FullRSTax && oracleTable == "EMS_RS_TAXABLE_EVENT") return "NV";
                if (code == TransactionType._83bElection && oracleTable == "EMS_RS_TAXABLE_EVENT") return "83b";
                if (code == TransactionType.RSTaxAtDeferral && oracleTable == "EMS_RS_TAXABLE_EVENT") return "DV";
                if (code == TransactionType.RSTaxAtRelease && oracleTable == "EMS_RS_TAXABLE_EVENT") return "DR";
                if (code == TransactionType.OptionExercise) return "OptionExercise";
                if (code == TransactionType.OptionGrant) return "OptionGrant";
                if (code == TransactionType.FullRSTax) return "FullRSTax";
                if (code == TransactionType.RSTaxAtDeferral) return "RSTaxAtDeferral";
                if (code == TransactionType.RSTaxAtRelease) return "RSTaxAtRelease";
                if (code == TransactionType.OptionExerciseSDS) return "OptionExerciseSDS";
                if (code == TransactionType.PerfPayment) return "PerfPayment";
                if (code == TransactionType.ISOExerciseNQSO) return "ISOExerciseNQSO";
                if (code == TransactionType.ISOExerciseSDS) return "ISOExerciseSDS";
                if (code == TransactionType._83bElection) return "83bElection";
                if (code == TransactionType.CRSUPayout) return "CRSUPayout";
                if (code == TransactionType.CPSUPayout) return "CPSUPayout";
                if (code == TransactionType.DividendTaxedAsDividend) return "DividendTaxedAsDividend";
                if (code == TransactionType.DividendTaxedAsOI) return "DividendTaxedAsOI";
                if (code == TransactionType.RSUREDate) return "RSUREDate";
                if (code == TransactionType.RSUREVestWRel) return "RSUREVestWRel";
                if (code == TransactionType.RSUREVestWDef) return "RSUREVestWDef";
            }
            else
            {
                if (code == TransactionType.OptionExercise) return "Stock Option Exercise";
                if (code == TransactionType.OptionGrant) return "Stock Option Grant";
                if (code == TransactionType.FullRSTax) return "Normal Vesting w/ Release";
                if (code == TransactionType.RSTaxAtDeferral) return "Vesting w/ Deferral";
                if (code == TransactionType.RSTaxAtRelease) return "Deferred Release";
                if (code == TransactionType.OptionExerciseSDS) return "Stock Option Exercise - Same Day Sale";
                if (code == TransactionType.PerfPayment) return "PSU Performance Payment";
                if (code == TransactionType.ISOExerciseNQSO) return "ISO Exercise - Taxed as NQSO";
                if (code == TransactionType.ISOExerciseSDS) return "ISO Exercise - Disqualifying Disposition";
                if (code == TransactionType._83bElection) return "RSA, PSS, RSP 83(b) Election";
                if (code == TransactionType.CRSUPayout) return "CRSU - Normal Vesting w/ Payout";
                if (code == TransactionType.CPSUPayout) return "CPSU - Normal Vesting w/ Payout";
                if (code == TransactionType.DividendTaxedAsDividend) return "Dividend Payout - DIVI";
                if (code == TransactionType.DividendTaxedAsOI) return "Dividend Payout - OI";
                if (code == TransactionType.RSUREDate) return "RSU/ DSU -  Retirement Eligibility Date";
                if (code == TransactionType.RSUREVestWRel) return "RSU/ DSU - Vest w/Release after Retirement Eligibility Date";
                if (code == TransactionType.RSUREVestWDef) return "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date";
            }

            throw new ArgumentException("Unsupported value for " + code);
        }

        public OrderStatus TranslateOrderStatus(string code, bool useOracleCode = false)
        {
            if (useOracleCode)
            {
                if (code.Trim().ToUpper() == "P") return OrderStatus.Pending;
                if (code.Trim().ToUpper() == "C") return OrderStatus.Cancelled;
                if (code.Trim().ToUpper() == "X") return OrderStatus.ErroredOut;
                if (code.Trim().ToUpper() == "F") return OrderStatus.Filled;
                if (code.Trim().ToUpper() == "I") return OrderStatus.PartialFill;
                if (code.Trim().ToUpper() == "B") return OrderStatus.Busted;
                if (code.Trim().ToUpper() == "Q") return OrderStatus.PendingCancellation;
            }
            else
            {
                if (code.Trim().ToUpper() == "PENDING") return OrderStatus.Pending;
                if (code.Trim().ToUpper() == "CANCELLED") return OrderStatus.Cancelled;
                if (code.Trim().ToUpper() == "ERRORED OUT") return OrderStatus.ErroredOut;
                if (code.Trim().ToUpper() == "FILLED") return OrderStatus.Filled;
                if (code.Trim().ToUpper() == "PARTIAL FILL") return OrderStatus.PartialFill;
                if (code.Trim().ToUpper() == "BUSTED") return OrderStatus.Busted;
                if (code.Trim().ToUpper() == "PENDING CANCELLATION") return OrderStatus.PendingCancellation;
            }
            
            throw new ArgumentException("Cannot translate " + code + " to a OrderStatus enum");
        }

        public string TranslateOrderStatus(OrderStatus code, bool useOracleCode = false)
        {
            if (useOracleCode)
            {
                if (code == OrderStatus.Pending) return "P";
                if (code == OrderStatus.Cancelled) return "C";
                if (code == OrderStatus.ErroredOut) return "X";
                if (code == OrderStatus.Filled) return "F";
                if (code == OrderStatus.PartialFill) return "I";
                if (code == OrderStatus.Busted) return "B";
                if (code == OrderStatus.PendingCancellation) return "Q";
            }
            else
            {
                if (code == OrderStatus.Pending) return "Pending";
                if (code == OrderStatus.Cancelled) return "Cancelled";
                if (code == OrderStatus.ErroredOut) return "Errored Out";
                if (code == OrderStatus.Filled) return "Filled";
                if (code == OrderStatus.PartialFill) return "Partial Fill";
                if (code == OrderStatus.Busted) return "Busted";
                if (code == OrderStatus.PendingCancellation) return "Pending Cancellation";
            }
            throw new ArgumentException("Unsupported value for " + code);
        }

        public OrderActionType TranslateOrderActionType(string code, bool useOracleCode = false)
        {
            if (useOracleCode)
            {
                if (code.Trim().ToUpper() == "") return OrderActionType.None;
                if (code.Trim().ToUpper() == "NA") return OrderActionType.NonMarketSale;
                if (code.Trim().ToUpper() == "MKT") return OrderActionType.Market;
                if (code.Trim().ToUpper() == "SELLMARKET") return OrderActionType.NonMarketSale;
                if (code.Trim().ToUpper() == "GTC") return OrderActionType.GoodTillCancelled;
                if (code.Trim().ToUpper() == "DAY") return OrderActionType.DayLimit;
                if (code.Trim().ToUpper() == "NON-MARKET SALE") return OrderActionType.NonMarketSale;
            }
            else
            {
                if (code.Trim().ToUpper() == "MARKET") return OrderActionType.Market;
                if (code.Trim().ToUpper() == "GOOD UNTIL CANCEL") return OrderActionType.GoodTillCancelled;
                if (code.Trim().ToUpper() == "DAY LIMIT") return OrderActionType.DayLimit;
                if (code.Trim().ToUpper() == "NON-MARKET SALE") return OrderActionType.NonMarketSale;
            }

            throw new ArgumentException("Cannot translate " + code + " to a OrderActionType enum");
        }

        public string TranslateOrderActionType(OrderActionType code)
        {
            if (code == OrderActionType.Market) return "Market";
            if (code == OrderActionType.GoodTillCancelled) return "Good Until Cancel";
            if (code == OrderActionType.DayLimit) return "Day Limit";
            if (code == OrderActionType.NonMarketSale) return "Non-Market Sale";
            throw new ArgumentException("Unsupported value for " + code);
        }

        public OrderCancellationReason TranslateOrderCancellationReason(string code)
        {
            if (code == "") return OrderCancellationReason.None;
            if (code.Trim().ToUpper() == "USER CANCELLED ORDER") return OrderCancellationReason.UserCancelledOrder;
            if (code.Trim().ToUpper() == "BLACKOUT PERIOD") return OrderCancellationReason.BlackoutPeriod;
            if (code.Trim().ToUpper() == "GRANT EXPIRED") return OrderCancellationReason.GrantExpired;
            if (code.Trim().ToUpper() == "EXERCISE NOT APPROVED") return OrderCancellationReason.ExerciseNotApproved;
            if (code.Trim().ToUpper() == "GRANT CANCELLED BY USER") return OrderCancellationReason.GrantCancelledByUser;
            if (code.Trim().ToUpper() == "VESTING SCHEDULE MODIFIED") return OrderCancellationReason.VestingScheduleModified;
            if (code.Trim().ToUpper() == "BUSTED TRADE") return OrderCancellationReason.BustedTrade;
            if (code.Trim().ToUpper() == "GRANT DELETED") return OrderCancellationReason.GrantDeleted;
            if (code.Trim().ToUpper() == "CANCELLED DUE TO EXERCISE DELETED") return OrderCancellationReason.CancelledDueToExerciseDeleted;
            if (code.Trim().ToUpper() == "ORDER EXPIRED") return OrderCancellationReason.OrderExpired;
            if (code.Trim().ToUpper() == "SYSTEM ERROR") return OrderCancellationReason.SystemError;
            if (code.Trim().ToUpper() == "SOA CANCELLED ORDER") return OrderCancellationReason.SOACancelledOrder;
            if (code.Trim().ToUpper() == "ADVISOR CANCELLED ORDER") return OrderCancellationReason.AdvisorCancelledOrder;
            throw new ArgumentException("Cannot translate " + code + " to a OrderCancellationReason enum");
        }

        public string TranslateOrderCancellationReason(OrderCancellationReason code)
        {
            if (code == OrderCancellationReason.UserCancelledOrder) return "User Cancelled Order";
            if (code == OrderCancellationReason.BlackoutPeriod) return "Blackout Period";
            if (code == OrderCancellationReason.GrantExpired) return "Grant Expired";
            if (code == OrderCancellationReason.ExerciseNotApproved) return "Exercise Not Approved";
            if (code == OrderCancellationReason.GrantCancelledByUser) return "Grant Cancelled by User";
            if (code == OrderCancellationReason.VestingScheduleModified) return "Vesting Schedule Modified";
            if (code == OrderCancellationReason.BustedTrade) return "Busted Trade";
            if (code == OrderCancellationReason.GrantDeleted) return "Grant Deleted";
            if (code == OrderCancellationReason.CancelledDueToExerciseDeleted) return "Cancelled due to exercise deleted";
            if (code == OrderCancellationReason.OrderExpired) return "Order Expired";
            if (code == OrderCancellationReason.SystemError) return "System Error";
            if (code == OrderCancellationReason.SOACancelledOrder) return "SOA Cancelled Order";
            if (code == OrderCancellationReason.AdvisorCancelledOrder) return "Advisor Cancelled Order";
            throw new ArgumentException("Unsupported value for " + code);
        }

        public WarrantStatus? TranslateWarrantStatus(string code)
        {
            if (!string.IsNullOrEmpty(code))
            {
                if (code == "A") return WarrantStatus.Active;
                if (code == "C") return WarrantStatus.Cancelled;
            }
            else
            {
                return null;
            }
            throw new ArgumentException("Unsupported value for " + code);
        }

        public string TranslateWarrantStatus(WarrantStatus? code)
        {
            if (!code.HasValue)
            {
                return String.Empty;
            }
            if (code == WarrantStatus.Active) return "A";
            if (code == WarrantStatus.Cancelled) return "C";

            throw new ArgumentException("Unsupported value for " + code);
        }

        public OrderType TranslateOrderType(string code)
        {
            if (code == "D") return OrderType.NewOrder;
            if (code == "F") return  OrderType.Cancel;
            if (code == "G") return OrderType.PriceChange;
            throw  new ArgumentException("Unsupported value for " + code);
        }
    }
}
