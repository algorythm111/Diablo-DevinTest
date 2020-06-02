using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using EM.DTO.Documents;
using FluentValidation;
using System.Windows.Forms;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class PackageDeleteValidator : AbstractValidator<PackageDTO>, IPackageDeleteValidator
    {
        public PackageDeleteValidator(IDocumentManagementRepository documentManagementRepository)
        {
            RuleFor(x => x).Must(x => x != null);
            RuleFor(x => x.Id).Must(x => x > 0);
            RuleFor(x => x.CompanyId).Must(x => x > 0);
            RuleFor(x => x.TotalReleased).Must(tr => tr == 0)
                .WithMessage("Package may not be deleted because released envelopes exist. To delete a package, all envelopes must first be voided.");
        }
    }
}
