using FluentValidation;

namespace EM.BusinessLogic.Documents.Validation
{
    public class DocumentValidator : AbstractValidator<Document>
    {
        public DocumentValidator()
        {
            RuleFor(x => x.FileName).NotEmpty();
            RuleFor(x => x.Id.Value).GreaterThan(0).When(x => x.Id.HasValue);
            RuleFor(x => x.Ordinal).GreaterThan((ushort)0);
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
