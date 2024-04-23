using FluentValidation;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class TaLetterCreateValidator : AbstractValidator<TaLetter>
    {
        public TaLetterCreateValidator()
        {
            Include(new TaLetterValidator());
            Include(new TaLetterControlNumberValidator());
            Include(new TaLetterTemplateValidator());
        }
    }

    public class TaLetterUpdateValidator : AbstractValidator<TaLetter>
    {
        public TaLetterUpdateValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            Include(new TaLetterValidator());

            When(x => x.Bytes != null, () =>
            {
                Include(new TaLetterTemplateValidator());
            });
        }
    }

    public class TaLetterUpdateControlNumberValidator : AbstractValidator<TaLetter>
    {
        public TaLetterUpdateControlNumberValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            Include(new TaLetterControlNumberValidator());
        }
    }

    public class TaLetterValidator : AbstractValidator<TaLetter>
    {
        public TaLetterValidator()
        {
            RuleFor(x => x.LetterName).NotEmpty().MaximumLength(255);
        }
    }

    public class TaLetterControlNumberValidator : AbstractValidator<TaLetter>
    {
        public TaLetterControlNumberValidator()
        {
            RuleFor(x => x.ControlNumber).GreaterThan(0);
            RuleFor(x => x.ControlNumberPrefix).MaximumLength(10);
        }
    }

    public class TaLetterTemplateValidator : AbstractValidator<TaLetter>
    {
        public TaLetterTemplateValidator()
        {
            RuleFor(x => x.Bytes).NotEmpty();
            RuleFor(x => x.Bytes.Length).LessThanOrEqualTo(20 * 1024 * 1024).When(x => x.Bytes != null);
            RuleFor(x => x.ContentType).MaximumLength(255).NotEmpty();
            RuleFor(x => x.LetterName).MaximumLength(300).NotEmpty();
        }
    }
}
