using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class VestingTemplateValidator : AbstractValidator<VestingTemplate>
    {
        public VestingTemplateValidator(IAwardValidationRepository awardValidationRepository, int companyId)
        {
            RuleFor(x => x.VestingTemplateSegments).SetCollectionValidator(new VestingTemplateSegmentValidator());
            RuleFor(x => x)
                .Must(x => awardValidationRepository.IsDuplicateVestingTemplateName(x.Id, x.ScheduleName, companyId))
                .WithMessage("A Vesting template already exists with this name. Please rename or modify the existing template.");
        }
    }
}
