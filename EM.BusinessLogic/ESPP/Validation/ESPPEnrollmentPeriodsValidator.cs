using System;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPEnrollmentPeriodsValidator : AbstractValidator<ESPPEnrollmentPeriod>
    {
        public ESPPEnrollmentPeriodsValidator(IESPPValidationRepository validationRepository, int companyId, int? enrollmentPeriodId)
        {
            RuleFor(x => x).Must(x => IsEnrollmentNumberValid(x.Id, x.EnrollmentNumber, companyId, validationRepository)).WithMessage("Enrollment number must be unique.");
            RuleFor(x => x).Must(x => IsCloseDateValid(x.OfferingPeriodId, x.EndDate, x.PurchasePeriodId, validationRepository)).WithMessage("Close Date cannot be Purchase Period End Date.");
            RuleFor(x => x).Must(x => isAnotherActiveEnrollmentPeriodPresent(x.OfferingPeriodId, x.BeginDate, x.EndDate, enrollmentPeriodId, validationRepository)).WithMessage("Active enrollment period already exists for the dates specified. Please choose different dates.");
            RuleFor(x => x.BeginDate != null);
            RuleFor(x => x.EndDate != null);
            RuleFor(x => !string.IsNullOrEmpty(x.Prefix));
            RuleFor(x => x).Must(x => x.BeginDate < x.EndDate).WithMessage("Open date should be less than Close date.");
        }

        [Transaction]
        public bool IsEnrollmentNumberValid(int enrollmentPeriodId, decimal enrollmentNumber, int companyId, IESPPValidationRepository repo)
        {
            return repo.IsEnrollmentNumberUnique(enrollmentPeriodId, enrollmentNumber, companyId);
        }

        [Transaction]
        public bool IsCloseDateValid(int offeringPeriodId, DateTime endDate, int? purchasePeriodId, IESPPValidationRepository repo)
        {
            return repo.IsCloseDateValid(offeringPeriodId, endDate, purchasePeriodId);
        }

        [Transaction]
        public bool isAnotherActiveEnrollmentPeriodPresent(int offeringPeriodId, DateTime enrollmentPeriodOpenDate, DateTime enrollmentPeriodCloseDate, int? enrollmentPeriodId, IESPPValidationRepository repo)
        {
            return repo.isAnotherActiveEnrollmentPeriodPresent(offeringPeriodId, enrollmentPeriodOpenDate, enrollmentPeriodCloseDate, enrollmentPeriodId);
        }
    }
}
