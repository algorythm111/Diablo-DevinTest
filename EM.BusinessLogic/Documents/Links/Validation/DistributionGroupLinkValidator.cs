using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Links.Validation
{
   public class DistributionGroupLinkValidator: LinkBaseValidator<DistributionGroupLink>
    {
        public DistributionGroupLinkValidator()
        {
            RuleFor(x => x.DistributionGroupId).GreaterThan(0);
        }
    }
}
