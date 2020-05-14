using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class GrantAcceptanceValidator : PackageBaseValidator<GrantAcceptance>
    {
        public GrantAcceptanceValidator()
        {
            RuleFor(x => x.Documents).Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
            RuleFor(x => x.Recipients).Must(x => x.Any(y => y is Dynamic && (y as Dynamic).DynamicType == RecipientDynamicType.LinkedGrants))
                .WithMessage($"Package must have a dynamic recipient that links to grants");
            //RuleForEach(x => x.Documents).SetValidator();
        }
    }
}
