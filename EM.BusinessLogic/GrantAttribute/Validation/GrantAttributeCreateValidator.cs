using FluentValidation;

namespace EM.BusinessLogic.GrantAttribute.Validation
{
    public class GrantAttributeCreateValidator : AbstractValidator<GrantAttributeToCreate>
    {
        private const int ListOfValueLimit = 100;
        private const int ValueMaxLength = 100;
        public GrantAttributeCreateValidator()
        {
            Include(x => new GrantAttributeValidator());

            RuleForEach(x => x.ListOfValues).ChildRules(res =>
            {
                res.RuleFor(x => x.Value).MaximumLength(ValueMaxLength);
            });

            RuleFor(x => x.ListOfValues)
            .Must(res => res == null || res.Count <= ListOfValueLimit)
            .WithMessage($"List of values can not be grater than {ListOfValueLimit}");
        }
    }
}
