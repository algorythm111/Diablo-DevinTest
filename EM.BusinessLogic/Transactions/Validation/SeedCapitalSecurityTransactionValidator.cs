using System;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class SeedCapitalSecurityTransactionValidator : AbstractValidator<SeedCapitalSecurityTransaction>
    {
        public SeedCapitalSecurityTransactionValidator(ITransactionValidationRepository valRepo)
        {
            RuleFor(x => x.Id).NotNull();
            RuleFor(x => x.CompanyId).NotNull();
            RuleFor(x => x.CertificateNumber).GreaterThan(0);
            RuleFor(x => x).Must(x => IsUniqueCertNumber(valRepo,x)).When(x => x.CertificateNumber != null).WithMessage("Certificate numbers must be unique");
            RuleFor(x => x.IssueDate).NotNull();
            RuleFor(x => x.IssueDate).LessThanOrEqualTo(DateTime.Now);
            RuleFor(x => x.Status).NotNull();
            RuleFor(x => x.IssueTypeCode).NotNull();
            RuleFor(x => x.EquityHolderId).NotNull();
            RuleFor(x => x.EquityHolderId).GreaterThan(0);
            RuleFor(x => x.DebtIssued).GreaterThan(0);
        }

        [Trace]
        private bool IsUniqueCertNumber(ITransactionValidationRepository valRepo,SeedCapitalSecurityTransaction trans)
        {
            return !valRepo.IsSeedCapitalCertNumberUsed(trans.CompanyId, trans.CertificateNumber);
        }
    }
}
