using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class ExercisePaymentShareElectionConfigurationValidator : AbstractValidator<ExercisePaymentShareElectionConfiguration>
    {
        public ExercisePaymentShareElectionConfigurationValidator()
        {
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.Undefined).When(x => x.AwardType == AwardType.NQSO);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.Undefined).When(x => x.AwardType == AwardType.ISO);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.Undefined).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.SellToCover).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.CashCheck).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.FromAccount).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.Loan).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.PayrollWithholding).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.SellAll).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.StockSwap).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.WithholdToCover).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.Undefined).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.SellToCover).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.CashCheck).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.FromAccount).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.Loan).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.PayrollWithholding).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.SellAll).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.StockSwap).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedGrantPaymentMethods).NotEqual(AwardPaymentMethod.WithholdToCover).When(x => x.AwardType == AwardType.CSAR);

            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.Undefined).When(x => x.AwardType == AwardType.NQSO);
            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.Undefined).When(x => x.AwardType == AwardType.ISO);
            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.StockSwap).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.Undefined).When(x => x.AwardType == AwardType.SSAR);
            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.SellToCover).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.StockSwap).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.WithholdToCover).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.SellAll).When(x => x.AwardType == AwardType.CSAR);
            RuleForEach(x => x.AllowedTaxPaymentMethods).NotEqual(TaxPaymentMethod.Undefined).When(x => x.AwardType == AwardType.CSAR);

            RuleForEach(x => x.AllowedShareElectionMethods).NotEqual(ShareElectionMethod.SellAll).When(x => x.AwardType == AwardType.CSAR); 
            RuleForEach(x => x.AllowedShareElectionMethods).NotEqual(ShareElectionMethod.SellRemaining).When(x => x.AwardType == AwardType.CSAR);

        }
    }
}
