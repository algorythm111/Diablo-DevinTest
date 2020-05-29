using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class CompanyContactValidator : RecipientBaseValidator<CompanyContact>
    {
        public CompanyContactValidator()
        {
            RuleFor(x => x.CompanyContactId).GreaterThan(0);
        }
    }
}
