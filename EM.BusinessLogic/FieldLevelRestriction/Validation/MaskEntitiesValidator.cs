using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.FieldLevelRestriction;
using FluentValidation;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction.Validation
{
    public class MaskEntitiesValidator : AbstractValidator<MaskEntitiesDTO>
    {
        public const string uniqueEntity = "Please add unique name to Entity, this name is already in use";
        public MaskEntitiesValidator(IMaskEntitiesValidationRepository repo)
        {
            RuleFor(x => x.MaskName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.CompanyId).NotEmpty();
            RuleFor(x => x).Must(x => IsNameUnique(repo, x.MaskName, x.CompanyId, x.MaskId)).WithMessage(uniqueEntity);
        }

        [Transaction]
        public bool IsNameUnique(IMaskEntitiesValidationRepository repo, string name, int companyId, int maskId)
        {
            return !repo.IsDuplicateName(name, companyId, maskId);
        }

    }
}
