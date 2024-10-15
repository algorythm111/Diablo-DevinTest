using System;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Utilities.Extensions;
using FluentValidation;
using Datadog.Trace.Annotations;


namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPForfeitureExpPercentValidator: AbstractValidator<ESPPForfeitureExpPercent>
    {
        public ESPPForfeitureExpPercentValidator(IESPPValidationRepository validationRepository)
        {
            RuleFor(x => x).Must(x =>IsForfeitureExpPercentUnique(x.Asofdate, x.CompanyId.ToInt(), x.ExperienceGroupId.ToInt(), x.Ppmonths.ToInt(),validationRepository))
                .WithMessage("Couldn't save record: The record you are trying to save already exists");
            RuleFor(x => x.ForfeitureExpPctId >0);
            RuleFor(x => x.Asofdate != null);
            RuleFor(x => x.ForfeiturePct != null);
        }

        [Trace]
        public bool IsForfeitureExpPercentUnique(DateTime asofdate, int companyId, int experiencegroupId, int ppmonths,IESPPValidationRepository repo)
        {
            return repo.IsForfeitureExpPercentUnique( asofdate,  companyId, experiencegroupId,  ppmonths);
        }
    }
}
