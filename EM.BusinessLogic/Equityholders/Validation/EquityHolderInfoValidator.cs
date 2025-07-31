using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderInfoValidator : AbstractValidator<EquityHolderInfo>
    {
        public EquityHolderInfoValidator()
        {
            RuleFor(x => x.AnnualSalary).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ExerciseTaxTreatment).Must(x => new string[] { "Pay With Exercise", "Payroll Withholding", "Form 1099" }.Contains(x)).WithMessage("Incorrect Exercise Tax Treatment value.");
            RuleFor(x => x.AwardTypes).NotEmpty().When(x => x.ExcludeFICATax);
        }
    }
}
