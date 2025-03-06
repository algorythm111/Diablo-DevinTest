using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.FieldLevelRestriction;
using FluentValidation;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction.Validation
{
    public class MaskEntitiesValidator : AbstractValidator<MaskEntitiesDTO>
    {
        public const string uniqueEntity = "Entity Name already exists";
        public MaskEntitiesValidator(IMaskEntitiesValidationRepository repo)
        {
            RuleFor(x => x.MaskName).NotEmpty().WithMessage("'Access Restriction Name' must not be empty.");
            RuleFor(x => x.MaskName).MaximumLength(50);
            RuleFor(x => x.CompanyId).NotEmpty();
            RuleFor(x => x).Must(x => IsNameUnique(repo, x.MaskName, x.CompanyId)).WithMessage(uniqueEntity);
        }

        [Trace]
        public bool IsNameUnique(IMaskEntitiesValidationRepository repo, string name, int companyId)
        {
            return !repo.IsDuplicateName(name, companyId);
        }

    }
}
