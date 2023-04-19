using FluentValidation;
using System.Text.RegularExpressions;

namespace EM.BusinessLogic.Documents.Validation
{
    public class DocumentValidator : AbstractValidator<Document>
    {
        private static readonly Regex documentNameRegex
            = new Regex("^[A-Za-z0-9 _\\.\\-]+$", RegexOptions.Compiled);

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
                .MaximumLength(200)
                .Matches(documentNameRegex);

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.Data)
                .NotEmpty()
                .WithMessage("Document cannot be empty.");

            // HTML to PDF converter is having troubles converting big files
            RuleFor(x => x.ContentLength)
                .LessThanOrEqualTo(1024 * 1024)
                .When(x => x.ContentType == "text/html")
                .WithMessage("HTML file size should not exceed 1 MiB.");
        }
    }
}
