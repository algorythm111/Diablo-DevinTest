using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class SecurityTransactionValidator : AbstractValidator<SecurityTransaction>
    {
        public SecurityTransactionValidator(ITransactionValidationRepository valRepo)
        {
            RuleFor(x => x.SharesIssued).GreaterThanOrEqualTo(1);
            RuleFor(x => x.SharePrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SharesFromTreasury).GreaterThanOrEqualTo(0);
            RuleFor(x => x.TreasuryStockCostBasis).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CertificateNumber).GreaterThanOrEqualTo(0);
            RuleFor(x => x).Must(x => IsUniqueCertNumber(valRepo,x)).When(x => x.Id == 0).WithMessage("Certificate numbers must be unique");
        }

        [Trace]
        private bool IsUniqueCertNumber(ITransactionValidationRepository valRepo,SecurityTransaction trans)
        {
            return !valRepo.IsCertNumberUsed(trans.CompanyId, trans.CertificateNumber, trans.Security.CertificatePrefix);
        }
    }
}
