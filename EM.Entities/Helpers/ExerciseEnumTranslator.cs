using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Transactions.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class ExerciseEnumTranslator : IExerciseEnumTranslator
    {
        [Transaction]
        public ExerciseStatus TranslateExerciseStatus(string code)
        {
            if (code.ToUpper().Trim() == "E") return ExerciseStatus.Elected;
            if (code.ToUpper().Trim() == "M") return ExerciseStatus.Modeled;
            if (code.ToUpper().Trim() == "T" || code.ToUpper().Trim() == "TRANSACTED") return ExerciseStatus.Transacted;
            if (code.ToUpper().Trim() == "S" || code.ToUpper().Trim() == "SETTLED") return ExerciseStatus.Settled;
            if (code.ToUpper().Trim() == "F") return ExerciseStatus.Final;
            if (code.ToUpper().Trim() == "C") return ExerciseStatus.Cancelled;
            if (code.ToUpper().Trim() == "P") return ExerciseStatus.Pending;
            throw new ArgumentException("Cannot translate " + code + " to a ExerciseStatus enum");
        }

        [Transaction]
        public string TranslateExerciseStatus(ExerciseStatus code)
        {
            if (code == ExerciseStatus.Elected) return "E";
            if (code == ExerciseStatus.Modeled) return "M";
            if (code == ExerciseStatus.Transacted) return "T";
            if (code == ExerciseStatus.Settled) return "S";
            if (code == ExerciseStatus.Final) return "F";
            if (code == ExerciseStatus.Cancelled) return "C";
            if (code == ExerciseStatus.Pending) return "P";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public ExerciseCancellationReason TranslateExerciseCancellationReason(int code)
        {
            if (code == 0) return ExerciseCancellationReason.NotCancelled;
            if (code == 1) return ExerciseCancellationReason.UserCancelledOrder;
            if (code == 2) return ExerciseCancellationReason.BlackoutPeriod;
            if (code == 3) return ExerciseCancellationReason.GrantExpired;
            if (code == 4) return ExerciseCancellationReason.ExerciseNotApproved;
            if (code == 5) return ExerciseCancellationReason.GrantCancelledByUser;
            if (code == 6) return ExerciseCancellationReason.VestingScheduleModified;
            if (code == 7) return ExerciseCancellationReason.BustedTrade;
            if (code == 8) return ExerciseCancellationReason.GrantDeleted;
            if (code == 9) return ExerciseCancellationReason.CancelledDueToExerciseDeleted;
            if (code == 10) return ExerciseCancellationReason.OrderExpired;
            if (code == 11) return ExerciseCancellationReason.SystemError;
            if (code == 12) return ExerciseCancellationReason.SOACancelledOrder;
            if (code == 13) return ExerciseCancellationReason.AdvisorCancelledOrder;
            throw new ArgumentException("Cannot translate " + code + " to a ExerciseCancellationReason enum");
        }

        [Transaction]
        public int TranslateExerciseCancellationReason(ExerciseCancellationReason code)
        {
            if (code == ExerciseCancellationReason.NotCancelled) return 0;
            if (code == ExerciseCancellationReason.UserCancelledOrder) return 1;
            if (code == ExerciseCancellationReason.BlackoutPeriod) return 2;
            if (code == ExerciseCancellationReason.GrantExpired) return 3;
            if (code == ExerciseCancellationReason.ExerciseNotApproved) return 4;
            if (code == ExerciseCancellationReason.GrantCancelledByUser) return 5;
            if (code == ExerciseCancellationReason.VestingScheduleModified) return 6;
            if (code == ExerciseCancellationReason.BustedTrade) return 7;
            if (code == ExerciseCancellationReason.GrantDeleted) return 8;
            if (code == ExerciseCancellationReason.CancelledDueToExerciseDeleted) return 9;
            if (code == ExerciseCancellationReason.OrderExpired) return 10;
            if (code == ExerciseCancellationReason.SystemError) return 11;
            if (code == ExerciseCancellationReason.SOACancelledOrder) return 12;
            if (code == ExerciseCancellationReason.AdvisorCancelledOrder) return 13;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public CommissionBasis TranslateCommissionBasis(string code)
        {
            if (code.ToUpper().Trim() == "A") return CommissionBasis.PerOneDollarOfSaleAmount;
            if (code.ToUpper().Trim() == "S") return CommissionBasis.PerShare;
            throw new ArgumentException("Cannot translate " + code + " to a CommissionBasis enum");
        }

        [Transaction]
        public string TranslateCommissionBasis(CommissionBasis code)
        {
            if (code == CommissionBasis.PerOneDollarOfSaleAmount) return "A";
            if (code == CommissionBasis.PerShare) return "S";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public StockSwapMethod TranslateStockSwapMethod(string code)
        {
            if (code.ToUpper().Trim() == "") return StockSwapMethod.None;
            if (code.ToUpper().Trim() == "A") return StockSwapMethod.Attestation;
            if (code.ToUpper().Trim() == "S") return StockSwapMethod.Surrender;
            throw new ArgumentException("Cannot translate " + code + " to a StockSwapMethod enum");
        }

        [Transaction]
        public string TranslateStockSwapMethod(StockSwapMethod code)
        {
            if (code == StockSwapMethod.None) return "";
            if (code == StockSwapMethod.Attestation) return "A";
            if (code == StockSwapMethod.Surrender) return "S";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public string TranslateExerciseFunding(ExerciseFunding? exerciseFunding)
        {
            return exerciseFunding.HasValue ? exerciseFunding.Value.ToString().ToUpper() : null;
        }

        [Transaction]
        public ExerciseFunding? TranslateExerciseFunding(string exerciseFunding)
        {
            return Enum.TryParse(exerciseFunding, true, out ExerciseFunding funding) ?
                funding : (ExerciseFunding?)null;
        }
    }
}
