using EM.BusinessLogic.Notifications.Enums;
using FluentValidation;
using System;

namespace EM.BusinessLogic.Notifications.Validation
{
    public class NotificationTokenValidator : AbstractValidator<NotificationToken>
    {
        public NotificationTokenValidator()
        {
            RuleFor(x => x.NotificationGroupCode).Must(x => Enum.IsDefined(typeof(NotificationGroupCode), x));
            RuleFor(x => x.TokenValue).NotEmpty();
        }
    }
}
