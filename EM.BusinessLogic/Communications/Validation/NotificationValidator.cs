using FluentValidation;

namespace EM.BusinessLogic.Communications.Validation
{
    public class NotificationValidator : AbstractValidator<Notification>
    {
        public NotificationValidator()
        {
            RuleFor(x => x.Id).NotNull();
            RuleFor(x => x.NotificationMessageId).NotNull();
            RuleFor(x => x.FromAddress).NotEmpty();
            RuleFor(x => x.Subject).NotEmpty();
        }
    }
}