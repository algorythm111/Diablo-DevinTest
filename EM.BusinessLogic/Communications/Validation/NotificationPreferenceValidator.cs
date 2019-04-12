using FluentValidation;

namespace EM.BusinessLogic.Communications.Validation
{
    public class NotificationPreferenceValidator : AbstractValidator<NotificationPreference>
    {
        public NotificationPreferenceValidator()
        {
            RuleFor(x => x.Id).NotNull();
            RuleFor(x => x.SendNotificationWhenHrpcFilesImportSuccessfullyWithNoErrors).NotNull();
            RuleFor(x => x.SendNotificationWhenHrpcFilesProcessSuccessfullyWithErrors).NotNull();
            RuleFor(x => x.SendNotificationWhenHrpcFilesAreReceivedAndProcessingFails).NotNull();
        }
    }
}