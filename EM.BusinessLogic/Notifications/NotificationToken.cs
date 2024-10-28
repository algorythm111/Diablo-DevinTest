using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Notifications.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Notifications
{
    public class NotificationToken : BaseEntity
    {
        public decimal? EntityId { get; set; }
        public NotificationQueueType NotificationQueueType { get; set; }
        public NotificationTypeCode NotificationTypeCode { get; set; }
        public string TokenValue { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new NotificationTokenValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
