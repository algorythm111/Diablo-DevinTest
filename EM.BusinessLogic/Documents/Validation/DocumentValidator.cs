using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Text.RegularExpressions;

namespace EM.BusinessLogic.Documents.Validation
{
    public class DocumentValidator : AbstractValidator<Document>
    {
        private static readonly Regex documentNameRegex
            = new Regex("^[A-Za-z0-9 _\\.\\-]+$", RegexOptions.Compiled);

        public DocumentValidator(IDocumentManagementRepository documentManagementRepository)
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

            When(x => x.ContentType == "text/html", () =>
            {
                // Syncfusion's HTML-to-PDF converter (currently used by EM) fails on large or broken HTML files.
                // When this library is updated or changed to a reliable one, the below checks may be removed.

                RuleFor(x => x.ContentLength)
                    .LessThanOrEqualTo(1000 * 1000)
                    .WithMessage("HTML file size should not exceed 1 MB.");

                RuleFor(x => x.Data)
                    .Must(x => documentManagementRepository.IsValidHtml(x))
                    .WithMessage("HTML file is not valid.");
            });
        }
    }
}
