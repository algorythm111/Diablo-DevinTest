using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class RecipientBaseValidator<T> : AbstractValidator<T> where T : RecipientBase
    {
        public RecipientBaseValidator()
        {
            RuleFor(x => x.Id.Value).GreaterThan(0).When(x => x.Id.HasValue);
            RuleFor(x => x.SignOrder).GreaterThan((ushort)0);
        }
    }
}
