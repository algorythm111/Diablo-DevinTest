using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class UserAccountNotificationValidator : AbstractValidator<UserAccountNotification>
    {

        public UserAccountNotificationValidator()
        {
            RuleFor(x => x.FromEmailAddress).NotEmpty();
            RuleFor(x => x.Subject).NotEmpty();
            RuleFor(x => x.EmailBody).NotEmpty();
            RuleFor(x => x.EmailBody.Length)
                .LessThanOrEqualTo(1000)
                .WithMessage("Email body is limited to 1000 characters.");
            RuleFor(x => x.TargetGroup).NotEmpty();
            RuleFor(x => x.UserIds)
                .NotEmpty()
                .When(x => x.TargetGroup == "S")
                .WithMessage("No users selected for sending notification.");
        }


    }
}
