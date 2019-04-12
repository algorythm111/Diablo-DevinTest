using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class LabelInfoValidator : AbstractValidator<LabelInfo>
    {
        public LabelInfoValidator()
        {
            RuleFor(x => x).Must(x => x.label1 == null || x.label1.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label2 == null || x.label2.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label3 == null || x.label3.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label4 == null || x.label4.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label5 == null || x.label5.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label6 == null || x.label6.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label7 == null || x.label7.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label8 == null || x.label8.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label9 == null || x.label9.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label10 == null || x.label10.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label11 == null || x.label11.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
            RuleFor(x => x).Must(x => x.label12 == null || x.label12.Length <= 250).WithMessage("Defined labels must be less than 250 characters.");
        }
    }
}
