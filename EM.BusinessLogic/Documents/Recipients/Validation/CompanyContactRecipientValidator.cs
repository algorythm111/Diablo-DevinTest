using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class CompanyContactRecipientValidator : RecipientBaseValidator<CompanyContactRecipient>
    {
        public CompanyContactRecipientValidator()
        {
            RuleFor(x => x.CompanyContactId).GreaterThan(0);
        }
    }
}
