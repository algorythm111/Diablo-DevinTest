using System;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Utilities.Extensions;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPElectionValidator : AbstractValidator<ESPPElection>
    {
        public ESPPElectionValidator(IESPPValidationRepository validationRepository)
        {
            RuleFor(x => x)
                .Must(
                    x => IsNotOverSingleContributionLimit(x.OfferingPeriodId, x.ElectionAmount.ToDecimal(), validationRepository))
                .When(x => x.ElectionContributionMethod != ElectionContributionMethod.Percentage)
                .WithMessage("Election amount exceeds Single Contribution Limit set for the offering period.");
            RuleFor(x => x)
                .Must(
                    x => IsValidElectionDate(x.OfferingPeriodId, x.EnrollmentPeriodId, x.ElectionDate, validationRepository))
                .WithMessage("Election date should fall within offering period date range.");
            RuleFor(x => x)
                .Must(x => !IsElectiongreaterthanOPorPlanSetting(x.ElectionAmount, x.ElectionContributionMethod, x.EnrollmentPeriodId, validationRepository))
                .When(x=> x.EsppContributionStatus == ESPPElectionStatus.None)
                .WithMessage("Election is not within the settings in OP/Plan");
            RuleFor(x => x)
                .Must(
                    x => !IsPurchaseonLastDateOfOP(x.OfferingPeriodId, x.ElectionDate, validationRepository))
                .WithMessage("Purchase is already completed");
        }


        [Trace]
        private bool IsNotOverSingleContributionLimit(int offeringPeriodId, decimal electionAmount, IESPPValidationRepository validationRepository)
        {
            return validationRepository.IsNotOverSingleContributionLimit(offeringPeriodId,  electionAmount);
        }

        [Trace]
        private bool IsValidElectionDate(int offeringPeriodId, int? enrollmentPeriodId, DateTime electionDate, IESPPValidationRepository validationRepository)
        {
            return validationRepository.IsValidElectionDate(offeringPeriodId, enrollmentPeriodId, electionDate);
        }

        [Trace]
        private bool IsElectiongreaterthanOPorPlanSetting(decimal? Election, ElectionContributionMethod electiontype, int? enrollmentPeriodId, IESPPValidationRepository validationRepo)
        {
            return validationRepo.IsElectiongreaterthanOPorPlanSetting(Election, electiontype, enrollmentPeriodId);
        }

        [Trace]
        private bool IsPurchaseonLastDateOfOP(int offeringPeriodId, DateTime electionDate, IESPPValidationRepository validationRepository)
        {
            return validationRepository.IsPurchaseonLastDateOfOP(offeringPeriodId,  electionDate);
        }
    }
}
