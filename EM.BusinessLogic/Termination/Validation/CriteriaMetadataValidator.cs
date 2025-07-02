using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class CriteriaMetadataValidator : AbstractValidator<CriteriaMetadata>
    {
        public CriteriaMetadataValidator()
        {
            RuleFor(x => x.CriteriaKey).NotEmpty();
        }
    }
}