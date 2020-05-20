using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts.Validators
{
    public class PhoneValidator : AbstractValidator<string>
    {
        public PhoneValidator()
        {
            this.RuleFor(s => s)
                .Matches(@"^\d{10,13}$");
        }
    }
}
