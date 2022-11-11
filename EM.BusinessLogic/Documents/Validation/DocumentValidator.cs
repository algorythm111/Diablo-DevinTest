using FluentValidation;

namespace EM.BusinessLogic.Documents.Validation
{
    public class DocumentValidator : AbstractValidator<Document>
    {
        public DocumentValidator()
        {
            RuleFor(x => x.FileName)
                .NotEmpty()
                .MaximumLength(300);

            RuleFor(x => x.Id.Value)
                .GreaterThan(0)
                .When(x => x.Id.HasValue);

            RuleFor(x => x.DocumentIndex)
                .GreaterThan((ushort)0);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(2000);
        }
    }
}
