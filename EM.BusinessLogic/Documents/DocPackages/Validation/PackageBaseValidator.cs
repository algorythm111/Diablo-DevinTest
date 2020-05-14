using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class PackageBaseValidator<T> : AbstractValidator<T> where T : PackageBase
    {
        public PackageBaseValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
