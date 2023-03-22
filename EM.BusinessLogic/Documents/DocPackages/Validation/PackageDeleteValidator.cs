using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.DTO.Documents;
using FluentValidation;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class PackageDeleteValidator : AbstractValidator<PackageDTO>, IPackageDeleteValidator
    {
        public PackageDeleteValidator()
        {
            RuleFor(x => x).Must(x => x != null);
            RuleFor(x => x.Id).Must(x => x > 0);
            RuleFor(x => x.CompanyId).Must(x => x > 0);
            RuleFor(x => x.TotalEnvelopeCount).Must(tr => tr == 0)
                .WithMessage("Package may not be deleted because an envelope exists.");
        }
    }
}
