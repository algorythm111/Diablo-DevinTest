using System;

namespace EM.DTO.Communications
{
    public class NotificationPreferenceDTO
    {
        public int Id { get; set; }

        //public PreferenceDTO ActivateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow { get; set; }
        public bool NotificationsEnabled { get; set; }

        public PreferenceDTO NotifyWhenAnOptionIsCreated { get; set; }
        public PreferenceDTO NotifyWhenARestrictedStockIsCreated { get; set; }

        public PreferenceDTO NotifyOfEmployeeOnlineAcknowledgement { get; set; }
        public PreferenceDTO ElectronicSignatureRequiredReauthenticationForEmployeeAcknowledgement { get; set; }
        public PreferenceDTO AllowEmployeeToAcknowledgeReceiptOfAwardOnline { get; set; }
        public PreferenceDTO AutomaticallyActivateOptionAwardsUponAcknowledgement { get; set; }
        public PreferenceDTO AutomaticallyActivateRestrictedStockAwardsUponAcknowledgement { get; set; }

        public PreferenceDTO SendNotification14DaysBeforeOptionsExpire { get; set; }
        public PreferenceDTO SendNotification30DaysBeforeOptionsExpire { get; set; }
        public PreferenceDTO SendNotification60DaysBeforeOptionsExpire { get; set; }
        public PreferenceDTO SendNotification90DaysBeforeOptionsExpire { get; set; }
        public PreferenceDTO SendNotification180DaysBeforeOptionExpire { get; set; }

        public PreferenceDTO SendNotification15DaysBeforeRetirementEligibility { get; set; }
        public PreferenceDTO SendNotification30DaysBeforeRetirementEligibility { get; set; }
        public PreferenceDTO SendNotification60DaysBeforeRetirementEligibility { get; set; }

        public PreferenceDTO SendNotificationWhenAnExerciseApprovalIsRequired { get; set; }
        public PreferenceDTO SendNotificationWhenAnExerciseIsApproved { get; set; }
        public PreferenceDTO SendNotificationWhenAnExerciseIsDenied { get; set; }
        public PreferenceDTO SendNotificationWhenAnExerciseStatuschange { get; set; }

        public PreferenceDTO SendNotificationWhenASection16EventHasOccurred { get; set; }
        public PreferenceDTO SendNotificationWhenAnRsTaxEventHasOccurred { get; set; }
        public PreferenceDTO SendNotificationWhenASecurityHasBeenIssued { get; set; }
        public PreferenceDTO SendNotificationWhenAnEmployeeIsTerminated { get; set; }
        public PreferenceDTO SendNotificationRegardingTheNextRsTaxableEvent { get; set; }
        public PreferenceDTO SendNotificationWhenABdbiFileIsSuccessfullyExportedImported { get; set; }
        public PreferenceDTO SendNotificationWhenABdbiFileIsFailedToExportImport { get; set; }

        public PreferenceDTO SendNotificationWhenCertificateIsExpiring { get; set; }
        public PreferenceDTO SendNotificationWhenHrpcFilesImportSuccessfullyWithNoErrors { get; set; }
        public PreferenceDTO SendNotificationWhenHrpcFilesProcessSuccessfullyWithErrors { get; set; }
        public PreferenceDTO SendNotificationWhenHrpcFilesAreReceivedAndProcessingFails { get; set; }
        public PreferenceDTO SendNotificationWhenNewParticipantIsCreated { get; set; }
        
        public string DefaultFromAddress { get; set; }

        public bool EnableSendToParticipant { get; set; }

        public bool EnableSendToRole { get; set; }

        public bool EnableSendToEmail { get; set; }

    }
}