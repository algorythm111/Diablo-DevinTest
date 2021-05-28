using System.ComponentModel;

namespace EM.BusinessLogic.Notifications.Enums
{
    public enum NotificationGroupCode
    {
        Ungrouped,
        OnBoarding,
        OnBoardingFeature,
        Transactions,
        Expirations,

        [Description("Preclearance")]
        PreClearanceFeature,

        [Description("Document Management")]
        DocumentManagementFeature,
    }
}
