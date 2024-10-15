using System;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPEnrollmentValidator : AbstractValidator<ESPPEnrollment>
    {
        public ESPPEnrollmentValidator(IESPPValidationRepository validationRepository)
        {
            RuleFor(x => x.Equityholder).NotEmpty();
            RuleFor(x => x.Status).NotEmpty();
            RuleFor(x => x.PlanId).NotNull();
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.EnrollmentPeriodId).NotEmpty();
            RuleFor(x => x.OfferingPeriodId).NotEmpty();
            RuleFor(x => x.ElectionType)
                .Must(x => x == ElectionContributionMethod.Dollar || x == ElectionContributionMethod.Percentage);
            RuleFor(x => x)
                .Must(
                    x => IsNoActiveEnrollment(x.OfferingPeriodId, x.Equityholder.Id,validationRepository)).When(x => x.Id == 0)
                    .WithMessage("The Participant is already enrolled ");
            RuleFor(x => x)
                .Must(
                    x => IsNotDuplicateEnrollment(x.OfferingPeriodId, x.Equityholder.Id, x.AsOfDate, validationRepository)).When(x => x.Id == 0)
                .WithMessage("Cannot have two enrollments in the same offering period and date");
            RuleForEach(x => x.PayrollElections).SetValidator(new ESPPElectionValidator(validationRepository)).When(x => x.Id == 0); // only for creating enrollment. for creating stand alone elections validation will be handeled in the election object.
        }

        [Trace]
        private bool IsNotDuplicateEnrollment(int offeringPeriodId, int equityholderId, DateTime enrollmentDate, IESPPValidationRepository validationRepository)
        {
            return validationRepository.IsNotDuplicateEnrollment(equityholderId, offeringPeriodId, enrollmentDate);
        }

        [Trace]
        private bool IsNoActiveEnrollment(int offeringPeriodId, int equityholderId, IESPPValidationRepository validationRepository)
        {
            return validationRepository.IsNoActiveEnrollment(equityholderId, offeringPeriodId);
        }
    }
}
