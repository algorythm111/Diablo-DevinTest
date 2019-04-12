using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPEligibilityValidator : AbstractValidator<ESPPEligibility>
    {
        public ESPPEligibilityValidator(IESPPValidationRepository validatoinRepository)
        {
            RuleFor(x => x.EnrollmentPeriod).NotEmpty();
            RuleFor(x => x.EligibilityStatus).Must(x => x == ESPPEligibilityStatus.EligbleToEnrollAndMakeElections || x == ESPPEligibilityStatus.EligibleToEnroll || x == ESPPEligibilityStatus.NotEligibleToEnroll);
            RuleFor(x => x.ContributionGroup >= 1 || x.ContributionGroup <= 9);
            RuleFor(x => x.EligibilityDate).NotEmpty();
            RuleFor(x => x)
                .Must(
                    y =>
                        IsUnqiueForEligibilityForNew(validatoinRepository, y.Equityholdercode,
                            y.EnrollmentNumber, y.CompanyId)).When(x => x.Id == 0).WithMessage("Deplicated partipant and enrollment number");
            RuleFor(x => x)
                .Must(
                    y =>
                        IsUnqiueForEligibilityForUpdate(validatoinRepository, y.Equityholdercode,
                            y.EnrollmentNumber, y.CompanyId, y.Id)).When(x => x.Id != 0).WithMessage("Deplicated partipant and enrollment number");
            RuleFor(x => x).Must(y => IsAuthenticationFieldValid(validatoinRepository, 1, y.CompanyId, y.AuthUserDefinedField1))
                .When(y => y.AuthUserDefinedField1 != null).WithMessage("AuthenticationField1 is not valid");
            RuleFor(x => x).Must(y => IsAuthenticationFieldValid(validatoinRepository, 2, y.CompanyId, y.AuthUserDefinedField2))
                .When(y => y.AuthUserDefinedField2 != null).WithMessage("AuthenticationField2 is not valid");
            RuleFor(x => x).Must(y => IsAuthenticationFieldValid(validatoinRepository, 3, y.CompanyId, y.AuthUserDefinedField3))
                .When(y => y.AuthUserDefinedField3 != null).WithMessage("AuthenticationField3 is not valid");
            RuleFor(x => x).Must(y => IsAuthenticationFieldValid(validatoinRepository, 4, y.CompanyId, y.AuthUserDefinedField4))
                .When(y => y.AuthUserDefinedField4 != null).WithMessage("AuthenticationField4 is not valid");

        }


        private bool ValidateNewVestingSchedule(IAwardValidationRepository awardValidationRepository, int awardId, DateTime asOf, int errorCode)
        {
            var result = awardValidationRepository.ValidateNewVestingSchedule(awardId, asOf);
            return result != errorCode;
        }

        private bool IsUnqiueForEligibilityForNew(IESPPValidationRepository validatoinRepository, string equityHolderCode,
            decimal? enrollmentNumber, int companyId)
        {
            return validatoinRepository.IsUnqiueForEligibilityForNew(equityHolderCode, enrollmentNumber, companyId);
        }

        private bool IsUnqiueForEligibilityForUpdate(IESPPValidationRepository validatoinRepository, string equityHolderCode,
            decimal? enrollmentNumber, int companyId, int eligibilityId)
        {
            return validatoinRepository.IsUnqiueForEligibilityForUpdate(equityHolderCode, enrollmentNumber, companyId, eligibilityId);
        }

        private bool IsAuthenticationFieldValid(IESPPValidationRepository validatoinRepository, int authenticationFieldNumber, int companyId, string val)
        {
            return validatoinRepository.IsAuthenticationFieldValid(authenticationFieldNumber, companyId, val);
        }
    }
}
