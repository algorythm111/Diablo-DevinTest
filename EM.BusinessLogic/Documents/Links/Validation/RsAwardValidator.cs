using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class RsAwardValidator : LinkBaseValidator<RsAward>
    {
        public RsAwardValidator()
        {
            RuleFor(x => x.RsAwardId).GreaterThan(0);
        }
    }
}
