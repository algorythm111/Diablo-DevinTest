using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class ExerciseSubmissionValidator : AbstractValidator<ExerciseSubmission>
    {
        // see the "code" in option_exercise_process.aspx.vb starting at line 611
        public ExerciseSubmissionValidator(ITransactionValidationRepository valRepo, IEquityHolderRepository eqHolderRepo, IAwardRepository awardRepository)
        {
            RuleFor(x => x.SharesToExercise).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SalePrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FMVforSharePayment).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FMVforExerciseDate).GreaterThanOrEqualTo(0);
            RuleFor(x => x.LimitPrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SurrenderedShares).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SharesToExercise).GreaterThan(0).When(x => x.ExerciseStatus == ExerciseStatus.Settled)
                .WithMessage("An exercise of 0 shares cannot be saved in a settled status.");
            RuleFor(x => x).Must(x => GrantNotExpired(valRepo, x)).WithMessage("Exercise is not allowed because this grant expired prior to the Exercise Date.");
            RuleFor(x => x).Must(x => ExercisableSharesNotExceeded(awardRepository, x)).WithMessage("Exercisable shares exceeded");
            RuleFor(x => x).Must(x => LimitPriceAboveGrantPrice(valRepo, x)).WithMessage("Limit Price less than Grant Price");
            RuleFor(x => x).Must(x => IsValid10b51TradeFlag(eqHolderRepo, x)).WithMessage("Equity holder is not 10b5-1 eligible");
            RuleFor(x => x).Must(x => EquityHolderNotInBlackout(valRepo, x)).WithMessage("Currently in Black Out");

            RuleFor(x => x.AwardPaymentMethod).Must(x =>
                    x == AwardPaymentMethod.SellToCover || x == AwardPaymentMethod.WithholdToCover ||
                    x == AwardPaymentMethod.StockSwap)
                .When(
                    x => //only validate the AwardPaymentMethod when it is NOT SSAR or CSAR because they don't require it.
                        !x.IsSar && x.ShareElectionMethod == ShareElectionMethod.SellRemaining)
                .WithMessage(
                    "If Share Election is Sell Remaining, Grant Price Payment Methods must be either STC, WHTC, or STOCKSWAP");

            RuleFor(x => x).Must(x => NotSaleAgainstUnvestedShares(x, valRepo)).WithMessage("Cashless and Sell To Cover exercises against Unvested shares are not allowed.");
        }

        [Trace]
        private bool GrantNotExpired(ITransactionValidationRepository valRepo, ExerciseSubmission exer)
        {
            return valRepo.IsGrantExpired(exer.AwardId, exer.ExerciseDate ?? DateTime.Now.Date) == false;
        }

        [Trace]
        private bool ExercisableSharesNotExceeded(IAwardRepository awardRepository, ExerciseSubmission exer)
        {
            return awardRepository.GetExerciseableShares(exer.AwardId, exer.ExerciseDate ?? DateTime.Now.Date) >= exer.SharesToExercise;
        }

        [Trace]
        private bool LimitPriceAboveGrantPrice(ITransactionValidationRepository valRepo, ExerciseSubmission exer)
        {
            if (exer.AwardPaymentMethod == AwardPaymentMethod.SellAll &&
                (exer.OrderActionType == OrderActionType.DayLimit || exer.OrderActionType == OrderActionType.GoodTillCancelled))
            {
                var grantPrice = valRepo.GetGrantPriceForExercise(exer.AwardId);
                if (exer.LimitPrice < grantPrice) return false;
            }
            return true;
        }

        [Trace]
        private bool EquityHolderNotInBlackout(ITransactionValidationRepository valRepo, ExerciseSubmission exer)
        {
            if (exer.Is10b51Trade)
            {
                return true;
            }

            bool isBlackout =
                valRepo.EquityHolderInBlackout(exer.AwardId, exer.EquityHolderId, exer.ExerciseDate ?? DateTime.Now.Date,
                    exer.AwardPaymentMethod, exer.TaxPaymentMethod, exer.ShareElectionMethod);

            if (isBlackout &&
                (exer.AwardPaymentMethod != AwardPaymentMethod.Undefined ||
                 exer.TaxPaymentMethod != TaxPaymentMethod.Undefined ||
                 exer.ShareElectionMethod == ShareElectionMethod.SellAll))
            {
                return false;
            }
            return true;
        }

        [Trace]
        private bool IsValid10b51TradeFlag(IEquityHolderRepository eqHolderRepo, ExerciseSubmission exer)
        {
            if (!exer.Is10b51Trade)
            {
                return true;
            }

            var latest10b51 = eqHolderRepo.GetLatestAsOf10b51(exer.EquityHolderId, exer.CompanyId, exer.ExerciseDate.GetValueOrDefault().Date);
            return latest10b51.Value;
        }

        [Trace]
        private bool NotSaleAgainstUnvestedShares(ExerciseSubmission exer, ITransactionValidationRepository valRepo)
        {
            bool isSale = exer.AwardPaymentMethod == AwardPaymentMethod.SellToCover ||
                exer.TaxPaymentMethod == TaxPaymentMethod.SellToCover ||
                exer.ShareElectionMethod == ShareElectionMethod.SellAll;

            if (!isSale)
            {
                return true;
            }

            return valRepo.ExerciseIsAgainstVestedSharesOnly(exer.AwardId, exer.SharesToExercise, exer.ExerciseDate.GetValueOrDefault(DateTime.Now).Date);
        }
    }
}

