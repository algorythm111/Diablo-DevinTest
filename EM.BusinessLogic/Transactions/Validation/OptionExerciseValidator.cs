using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Transactions.Enums;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class OptionExerciseValidator : AbstractValidator<OptionExercise>
    {
        public OptionExerciseValidator(ITransactionValidationRepository valRepo)
        {
            RuleFor(x => x.SequenceNumber).GreaterThanOrEqualTo(0);
            RuleFor(x => x.GrantPrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.TaxableGain).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SharesExercised).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CashDistributed).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SharesDistributed).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SharesEarlyExercised).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SalePrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.GrossProceeds).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CashFromAccount).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PreOwnedSharesSold).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PreOwnedSharesPrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.TotalTaxesDue).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CommissionRate).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CommissionAmount).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CommissionMinimum).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DwacFee).GreaterThanOrEqualTo(0);
            RuleFor(x => x.WireFee).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SecFee).GreaterThanOrEqualTo(0);
            RuleFor(x => x.MarginInterestFee).GreaterThanOrEqualTo(0);
            RuleFor(x => x.BrokerFee).GreaterThanOrEqualTo(0);
            RuleFor(x => x.BrokerTransactionFees).GreaterThanOrEqualTo(0);
            RuleFor(x => x.OtherBrokerExpenses).GreaterThanOrEqualTo(0);
            RuleFor(x => x.TransactionFees).GreaterThanOrEqualTo(0);
            RuleFor(x => x.BrokerFees).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FeesAndCommissions).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FMVonExerciseDate).GreaterThanOrEqualTo(0);
            RuleFor(x => x.WithholdToCoverFMV).GreaterThanOrEqualTo(0);
            RuleFor(x => x.StockSwapFMV).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SARAppreciationFMV).GreaterThanOrEqualTo(0);
            RuleFor(x => x.TotalGrantPrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ValueOfSharesExercised).GreaterThanOrEqualTo(0);
            RuleFor(x => x.OrdinaryIncome).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SellRemainingTaxableGain).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SurrenderedShares).GreaterThanOrEqualTo(0);
            RuleFor(x => x.UpResidualTreatment).NotNull();
            RuleFor(x => x.DownResidualTreatment).NotNull();
            RuleFor(x=>x).Must(x=>SettledFieldsNotChanging(valRepo,x)).When(x=>x.ExerciseStatus == ExerciseStatus.Settled || x.ExerciseStatus == ExerciseStatus.Final).WithMessage("Settled exercises cannot be altered");
        }

        [Trace]
        private bool SettledFieldsNotChanging(ITransactionValidationRepository valRepo, OptionExercise exer)
        {
            // see Brad's doc for fields that shouldn't change when an exercise is in a settled state
            var priorState = valRepo.GetPreChangedExercise(exer.CompanyId, exer.Id);
            if (priorState == null) return true;
            if (priorState.ExerciseDate != exer.ExerciseDate?.Date) return false;
            if (priorState.SharesExercised != exer.SharesExercised) return false;
            if (priorState.ClientExerciseId != exer.ClientExerciseId) return false;
            // the plan based rounding rule reverse mapper defaults to down when null. null is invalid for exercises, so do the same default when encountering Oracle data pollution.
            if ((priorState.GrantPriceRoundingRule ?? RoundingRule.Down) != exer.GrantPriceRoundingRule) return false;
            if ((priorState.TaxPaymentRoundingRule ?? RoundingRule.Down) != exer.TaxPaymentRoundingRule) return false;
            if (priorState.UpResidualTreatment != exer.UpResidualTreatment) return false;
            if (priorState.DownResidualTreatment != exer.DownResidualTreatment) return false;
            if (priorState.FMVonExerciseDate != exer.FMVonExerciseDate) return false;
            if (priorState.WithholdToCoverFMV != exer.WithholdToCoverFMV) return false;
            if (priorState.StockSwapFMV != exer.StockSwapFMV) return false;
            if (priorState.ElectionDate83b != exer.ElectionDate83b?.Date) return false;
            if (priorState.SettlementDate != exer.SettlementDate?.Date) return false;
            if (priorState.FeesAndCommissions != exer.FeesAndCommissions) return false;
            if (priorState.ShippingHandlingFees != exer.ShippingHandlingFees) return false;
            if (priorState.SecFee != exer.SecFee) return false;
            if (priorState.BrokerFee != exer.BrokerFee) return false;
            if (priorState.BrokerFees != exer.BrokerFees) return false;
            if (priorState.TransactionFees != exer.TransactionFees) return false;

            return true;
        }
    }
}
