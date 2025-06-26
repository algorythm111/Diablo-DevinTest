using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.EquityHolderAttribute.Validation;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderValidator : AbstractValidator<EquityHolder>
    {
        public EquityHolderValidator(IEquityHolderValidationRepository repo, bool neverBeenTerminated = false)
        {
            RuleFor(x => x.FirstName).MaximumLength(50);
            RuleFor(x => x.MiddleName).MaximumLength(25);
            RuleFor(x => x.LastName).MaximumLength(50);
            RuleFor(x => x.OwnerName).MaximumLength(250);
            RuleFor(x => x.NickName).MaximumLength(50);
            RuleFor(x => x.TransferAgentAccountNumber).MaximumLength(50);
            RuleFor(x => x.ReferenceField).MaximumLength(250);
            RuleFor(x => x.Comments).MaximumLength(1000);

            When(x => string.IsNullOrEmpty(x.OwnerName), () =>
            {
                RuleFor(x => x.FirstName).NotEmpty();
                RuleFor(x => x.LastName).NotEmpty();
            });
            When(x => string.IsNullOrEmpty(x.FirstName) || string.IsNullOrEmpty(x.LastName), () =>
            {
                RuleFor(x => x.OwnerName).NotEmpty();
            });

            //RuleFor(x => x.GetUniqueAsOfDates().Min(y=>y.Date))
            //    .GreaterThanOrEqualTo(x => x.EquityHolderCompanyInfo.HireDate.Value.Date)
            //    .When(x=>x.GetUniqueAsOfDates().Count > 1)
            //    .WithMessage("Hire date must be less or equal to the lowest 'As Of' date");

            RuleFor(x => x.EquityHolderCode).NotEmpty().MaximumLength(25);

            RuleFor(x => x)
                .Must(x => IsUniqueEquityholderCode(repo, x.EquityHolderCode, x.CompanyId, x.Id))
                .WithMessage("Participant ID must be unique per participant.");
            RuleFor(x => x).Must(x => IsUniqueTaxId(repo, x.TaxID, x.CompanyId, x.Id)).WithMessage("Tax ID's must be unique per participant");

            RuleFor(x => x.TerminationOverrides)
                .Empty()
                .When(x => x.EquityHolderCompanyInfo.Status != EquityHolderStatus.Terminated || x.EquityHolderCompanyInfo.TerminationTypeId <= 459);

            RuleFor(x => x.EquityHolderCompanyInfo).SetValidator(new EquityHolderCompanyInfoValidator(neverBeenTerminated));
            RuleFor(x => x.EquityHolderInfo).SetValidator(new EquityHolderInfoValidator());
            RuleFor(x => x.ResidentialAddress).SetValidator(new AddressValidator());
            RuleFor(x => x.BusinessAddress).SetValidator(new AddressValidator());
            RuleFor(x => x).Must(x => ValidateTermination(repo, x)).WithMessage("Termination date cannot be prior to any cancellation as of date.");
            RuleFor(x => x).Must(x => ValidateTerminationWithRepurchase(repo, x)).WithMessage("Termination date cannot be prior to any repurchase as of date.");
            RuleFor(x => x).Must(x => ValidateTerminationWithEventDate(repo, x)).WithMessage("Termination date must be on or after any taxable event date for this participant.");
            RuleFor(x => x.CompensationHistory).Must((e, x) => repo.IsValidCompensationCurrencies(e.Id, e.CompanyId, x))
                                               .When(e => repo.IsMultiCurrencyEnabled(e.CompanyId))
                                               .WithMessage("Invalid Compensation Currencies");

            RuleForEach(x => x.Beneficiaries).SetValidator(new EquityHolderBeneficiaryValidator(repo));
            RuleForEach(x => x.TerminationOverrides).SetValidator(new TerminationOverrideValidator());
            RuleForEach(x => x.TerminationDetails).SetValidator(new TerminationDetailValidator());
            RuleForEach(x => x.EquityHolderAttributes).SetValidator(new EquityHolderAttributeMappingValidator());
        }

        [Trace]
        private bool IsUniqueTaxId(IEquityHolderValidationRepository repo, string taxId, int companyId, int equityHolderId)
        {
            if (string.IsNullOrEmpty(taxId) || taxId == "000-00-0000") return true;
            return repo.IsUniqueTaxId(taxId, companyId, equityHolderId);

        }

        [Trace]
        private bool IsUniqueEquityholderCode(IEquityHolderValidationRepository repo, string equityholderCode,
            int companyId, int equityHolderId)
        {
            return repo.IsUniqueEquityholderCode(equityholderCode, companyId, equityHolderId);
        }

        [Trace]
        private bool ValidateTermination(IEquityHolderValidationRepository repo, EquityHolder equityHolder)
        {
            if (equityHolder.EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
            {
                return repo.IsTerminationDateBeforeCancellationDateForGrant(equityHolder);
            }
            return true;
        }

        [Trace]
        private bool ValidateTerminationWithRepurchase(IEquityHolderValidationRepository repo, EquityHolder equityHolder)
        {
            if (equityHolder.EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
            {
                return repo.IsTerminationDateBeforeRepurchaseDateForGrant(equityHolder);
            }
            return true;
        }

        [Trace]
        private bool ValidateTerminationWithEventDate(IEquityHolderValidationRepository repo, EquityHolder equityHolder)
        {
            if (equityHolder.EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
            {
                return repo.IsTerminationDateBeforeEventDateForGrant(equityHolder);
            }
            return true;
        }
    }
}
