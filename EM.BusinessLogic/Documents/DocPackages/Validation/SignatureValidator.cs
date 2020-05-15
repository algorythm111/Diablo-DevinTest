using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class SignatureValidator : PackageBaseValidator<Signature>
    {
        public SignatureValidator()
        {
            RuleFor(x => x.Documents).Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
        }
    }
}
