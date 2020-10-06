using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ManagementCarveOutSecurityValidator : AbstractValidator<ManagementCarveOutSecurity>
    {
        public ManagementCarveOutSecurityValidator()
        {
            RuleFor(x => x.CarveOutName).Length(1, 60).Matches(@"^[0-9a-zA-Z ]+$");
            RuleFor(x => x.IssueDate).NotEmpty();
            RuleForEach(x => x.Details).SetValidator(x => new EquityDetailValidator(x));
            RuleFor(x => x.Details).Must(Must)
                .WithMessage("Ending value on the row prior cannot be greater than the starting value on the next row");

            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Amount).LessThanOrEqualTo(100).When(x => x.CarveOutBasis == CarveOutBasis.FixedRate);

            // If Payout Basis is equal to Enterprise Value and Carve-Out Basis is equal to Variable Amount ($) 
            // then a new card should appear with the following details.
            RuleFor(x => x.Details.Count).Empty().When(x => x.PayoutBasis != PayoutBasis.EnterpriseValue && x.CarveOutBasis != CarveOutBasis.VariableAmount);
        }

        private bool Must(IList<ManagementCarveOutDetail> x)
        {
            return x.Zip(x.Skip(1), (a, b) => new { a, b }).All(p => p.a.EndValue < p.b.StartValue);
        }
    }
}
