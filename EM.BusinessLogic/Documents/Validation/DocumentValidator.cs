using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Text.RegularExpressions;

namespace EM.BusinessLogic.Documents.Validation
{
    public class DocumentValidator : AbstractValidator<Document>
    {
        private static readonly Regex documentNameRegex
            = new Regex("^[A-Za-z0-9 _\\.\\-&]+$", RegexOptions.Compiled);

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

            RuleFor(x => x.Data)
                .Must(x => documentManagementRepository.IsValidMsDocFile(x))
                .When(x => x.ContentType == "application/msword"
                        || x.ContentType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
                .WithMessage("Microsoft Word Document file is not valid.");

            When(x => x.ContentType == "text/html", () =>
            {
                // Syncfusion's HTML-to-PDF converter (currently used by EM) fails on large or broken HTML files.
                // When this library is updated or changed to a reliable one, the below checks may be removed.

                RuleFor(x => x.ContentLength)
                    .LessThanOrEqualTo(1000 * 1000)
                    .WithMessage("HTML file size should not exceed 1 MB.");

                RuleFor(x => x.Data)
                    .Must(x => documentManagementRepository.HasHtmlParseErrors(x))
                    .WithMessage("HTML file is not valid.");
            });
        }
    }
}
