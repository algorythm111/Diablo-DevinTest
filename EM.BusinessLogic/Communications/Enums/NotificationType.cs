using System.ComponentModel;

namespace EM.BusinessLogic.Communications.Enums
{
    public enum NotificationType
    {
        [Description("Activate (checked) or Suspend (unchecked) the notifications you have selected (checked) below.")]
        EMAILACTIVE,
        [Description("Notify when an Option is created (default is to grantee*).")]
        EEOPTIONNOTIFYFLAG,
        [Description("Notify when a Restricted Stock is created (default is to grantee*).")]
        EERSNOTIFYFLAG,
        [Description("Notify of employee online acknowledgement (default is to SOA*).")]
        SOANOTIFYOFEEACTIONFLAG,
        [Description("Electronic Signature Required (reauthentication) for employee acknowledgement.")]
        ELECTRONICSIGNREQFLAG,
        [Description("Allow employee to acknowledge receipt of award online.")]
        EEALLOWONLINEACK,
        [Description("Automatically activate Option Awards upon acknowledgement.")]
        OPTIONAUTOACTIVATIONFLAG,
        [Description("Automatically activate Restricted Stock Awards upon acknowledgement.")]
        RSAUTOACTIVATIONFLAG,
        [Description("Send notification 14 days before options expire (default to grantee*).")]
        OPTIONEXPIRE14,
        [Description("Send notification 30 days before options expire (default to grantee*).")]
        OPTIONEXPIRE30,
        [Description("Send notification 60 days before options expire (default to grantee*).")]
        OPTIONEXPIRE60,
        [Description("Send notification 90 days before options expire (default to grantee*).")]
        OPTIONEXPIRE90,
        [Description("Send notification 180 days before options expire (default to grantee*).")]
        OPTIONEXPIRE180,
        [Description("Send notification 15 days before retirement eligibility (default to grantee*).")]
        RETELIGIBILITY15,
        [Description("Send notification 30 days before retirement eligibility (default to grantee*).")]
        RETELIGIBILITY30,
        [Description("Send notification 60 days before retirement eligibility (default to grantee*).")]
        RETELIGIBILITY60,
        [Description("Send notification when an exercise approval is required (default to SOA*).")]
        EXERCISEAPPROVALNEEDED,
        [Description("Send notification when an exercise is approved.")]
        EXERCISEAPPROVED,
        [Description("Send notification when an exercise is denied.")]
        EXERCISEDENIED,
        [Description("Send notification when an exercise\'s status changes.")]
        EXERCISESETTLED,
        [Description("Send notification when a Section 16 event has occurred.")]
        SECTION16EVENT,
        [Description("Send notification when a RS Tax event has occurred.")]
        RSTAXEVENT,
        [Description("Send notification when a Security has been issued.")]
        SECURITYISSUE,
        [Description("Send notification when an Employee is terminated.")]
        EMPTERMEVENT,
        [Description("Send notification regarding the next RS taxable event.")]
        FUTURERSTAXABLEEVENT,
        [Description("Send notification when a BDBI file has successfully exported/imported.")]
        BDBIFILESUCCESS,
        [Description("Send notification when a BDBI file has failed to export/import.")]
        BDBIFILEFAILURE,
        [Description("Send notification when a certificate is expiring.")]
        EXPIRINGCERTIFICATE,
        [Description("Send notification when HRPC files import successfully with no errors.")]
        HRPCSUCCESSNOERRORS,
        [Description("Send notification when HRPC files process successfully with errors.")]
        HRPCSUCCESSWITHERRORS,
        [Description("Send notification when HRPC files are received and processing fails.")]
        HRPCFAILURE,
        [Description("Send notification when new participant is created.")]
        PARTICIPANTSUCCESS

    }
}
