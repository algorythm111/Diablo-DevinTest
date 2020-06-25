using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class CommpanyContactLinkValidator :LinkBaseValidator<CompanyContactLink>
    {
        public CommpanyContactLinkValidator()
        {
            RuleFor(x => x.CompanyContactId).GreaterThan(0);
        }
    }
}
