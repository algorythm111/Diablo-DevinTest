using EM.BusinessLogic.Communications.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;

namespace EM.BusinessLogic.Communications
{
    public class NotificationPreference : BaseEntity
    {
        //public Preference ActivateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow { get; set; }
        public bool NotificationsEnabled { get; set; }
        public string DefaultFromAddress { get; set; }
        public bool EnableSendToParticipant { get; set; }
        public bool EnableSendToRole { get; set; }
        public bool EnableSendToEmail { get; set; }

        /// <summary>
        /// Save notification
        /// </summary>
        /// <param name="communicationRepository"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public ISaveResult Save(ICommunicationRepository communicationRepository, int companyId, int userId)
        {
            var result = Validate();
            if (IsValid)
            {
                return communicationRepository.SaveNotificationPreference(this, companyId, userId);
            }


            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        public ValidationResult Validate()
        {
            var validator = new NotificationPreferenceValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}