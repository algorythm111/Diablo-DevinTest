using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Notifications.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Notifications
{
    public class NotificationToken : BaseEntity
    {
        public int? EquityHolderId { get; set; }
        public NotificationGroupCode NotificationGroupCode { get; set; }
        public string TokenValue { get; set; }

        public ValidationResult Validate()
        {
            var validator = new NotificationTokenValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
