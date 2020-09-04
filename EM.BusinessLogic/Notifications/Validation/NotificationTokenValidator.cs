using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications.Enums;
using FluentValidation;
using System;

namespace EM.BusinessLogic.Notifications.Validation
{
    public class NotificationTokenValidator : AbstractValidator<NotificationToken>
    {
        public NotificationTokenValidator()
        {
            RuleFor(x => x.EntityId.Value).GreaterThan(0).When(x => x.EntityId.HasValue);
            RuleFor(x => x.NotificationQueueType).Must(x => Enum.IsDefined(typeof(NotificationQueueType), x));
            RuleFor(x => x.NotificationTypeCode).Must(x => Enum.IsDefined(typeof(NotificationTypeCode), x));
            RuleFor(x => x.TokenValue).NotEmpty();
        }
    }
}
