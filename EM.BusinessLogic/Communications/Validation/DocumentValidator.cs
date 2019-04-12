using FluentValidation;

namespace EM.BusinessLogic.Communications.Validation
{
    public class DocumentValidator : AbstractValidator<Document>
    {
        public DocumentValidator()
        {
            RuleFor(x => x.Id).NotNull();
            RuleFor(x => x.CompanyId).NotEmpty();
            RuleFor(x => x.DocumentName).NotEmpty();
        }
    }
}
