using FluentValidation;

namespace EM.BusinessLogic.Communications.Validation
{
    public class OgcNotificationValidator : AbstractValidator<OgcNotification>
    {
        public OgcNotificationValidator()
        {
            RuleFor(x => x.FromEmailAddress).NotEmpty();
            RuleFor(x => x.Subject).NotEmpty();
            RuleFor(x => x.EmailBody.Length).LessThanOrEqualTo(1000).WithMessage("Email body is limited to 1000 characters.");
        }
    }
}