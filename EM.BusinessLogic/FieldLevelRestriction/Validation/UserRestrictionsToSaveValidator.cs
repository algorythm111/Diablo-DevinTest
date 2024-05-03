using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction.Validation
{
    public class UserRestrictionsToSaveValidator : AbstractValidator<UserRestrictionsToSave>
    {
        public UserRestrictionsToSaveValidator()
        {
            RuleFor(x => x.UserIds)
            .NotNull()
            .NotEmpty().
            Must(x => x.Count() > 0);

            RuleFor(x => x.Restrictions)
            .NotNull()
            .NotEmpty().
            Must(x => x.Count() > 0);
        }
    }
}
