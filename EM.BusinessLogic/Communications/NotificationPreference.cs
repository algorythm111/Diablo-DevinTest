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

        public Preference NotifyWhenAnOptionIsCreated { get; set; }
        public Preference NotifyWhenARestrictedStockIsCreated { get; set; }

        public Preference NotifyOfEmployeeOnlineAcknowledgement { get; set; }
        public Preference ElectronicSignatureRequiredReauthenticationForEmployeeAcknowledgement { get; set; }
        public Preference AllowEmployeeToAcknowledgeReceiptOfAwardOnline { get; set; }
        public Preference AutomaticallyActivateOptionAwardsUponAcknowledgement { get; set; }
        public Preference AutomaticallyActivateRestrictedStockAwardsUponAcknowledgement { get; set; }

        public Preference SendNotification14DaysBeforeOptionsExpire { get; set; }
        public Preference SendNotification30DaysBeforeOptionsExpire { get; set; }
        public Preference SendNotification60DaysBeforeOptionsExpire { get; set; }
        public Preference SendNotification90DaysBeforeOptionsExpire { get; set; }
        public Preference SendNotification180DaysBeforeOptionExpire { get; set; }

        public Preference SendNotification15DaysBeforeRetirementEligibility { get; set; }
        public Preference SendNotification30DaysBeforeRetirementEligibility { get; set; }
        public Preference SendNotification60DaysBeforeRetirementEligibility { get; set; }

        public Preference SendNotificationWhenAnExerciseApprovalIsRequired { get; set; }
        public Preference SendNotificationWhenAnExerciseIsApproved { get; set; }
        public Preference SendNotificationWhenAnExerciseIsDenied { get; set; }
        public Preference SendNotificationWhenAnExerciseStatuschange { get; set; }

        public Preference SendNotificationWhenASection16EventHasOccurred { get; set; }
        public Preference SendNotificationWhenAnRsTaxEventHasOccurred { get; set; }
        public Preference SendNotificationWhenASecurityHasBeenIssued { get; set; }
        public Preference SendNotificationWhenAnEmployeeIsTerminated { get; set; }
        public Preference SendNotificationRegardingTheNextRsTaxableEvent { get; set; }
        public Preference SendNotificationWhenABdbiFileIsSuccessfullyExportedImported { get; set; }
        public Preference SendNotificationWhenABdbiFileIsFailedToExportImport { get; set; }

        public Preference SendNotificationWhenCertificateIsExpiring { get; set; }
        public Preference SendNotificationWhenHrpcFilesImportSuccessfullyWithNoErrors { get; set; }
        public Preference SendNotificationWhenHrpcFilesProcessSuccessfullyWithErrors { get; set; }
        public Preference SendNotificationWhenHrpcFilesAreReceivedAndProcessingFails { get; set; }
        public Preference SendNotificationWhenNewParticipantIsCreated { get; set; }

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