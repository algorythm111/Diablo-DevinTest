using System;
using EM.BusinessLogic.Transactions.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Transactions.SeedCapital.Validation
{
    internal sealed class SeedCapitalIssuanceValidator : AbstractValidator<SeedCapitalIssuance>
    {
        public SeedCapitalIssuanceValidator()
        {
            RuleFor(i => i.CertificateNumber).GreaterThan(0);
            RuleFor(i => i.CompanyId).NotNull();
            RuleFor(i => i.DateIssued).LessThanOrEqualTo(DateTime.Now);
            RuleFor(i => i.PrincipalIssued).GreaterThan(0);
            RuleFor(i => i.EquityHolderId).GreaterThan(0);
            RuleFor(i => i.IssuanceType).Must(t => t == IssueType.ConvertibleDebtIssuance || t == IssueType.SafeIssuance);

            When(i => i.Id > 0, () => {
                                    RuleFor(i => i.SeedCapitalIdNumber).NotEmpty()
                                        .WithMessage("A valid and unique Seed Capital ID Number is required");
                                });

            When(i => i.WarrantCoverage, () => RuleFor(i => i.WarrantCoveragePercentage)
                                                 .Cascade(CascadeMode.StopOnFirstFailure)
                                                 .NotNull()
                                                 .GreaterThan(0m)
                                                 .LessThanOrEqualTo(100m));
        }
    }
}