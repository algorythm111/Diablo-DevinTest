using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class LinkBaseValidator<T> : AbstractValidator<T> where T : LinkBase
    {
        public LinkBaseValidator()
        {
            RuleFor(x => x.Id.Value).GreaterThan(0).When(x => x.Id.HasValue);
        }
    }
}
