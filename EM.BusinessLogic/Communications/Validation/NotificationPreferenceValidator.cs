using FluentValidation;

namespace EM.BusinessLogic.Communications.Validation
{
    public class NotificationPreferenceValidator : AbstractValidator<NotificationPreference>
    {
        public NotificationPreferenceValidator()
        {
            RuleFor(x => x.Id).NotNull();
        }
    }
}