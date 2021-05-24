using System.ComponentModel;

namespace EM.BusinessLogic.Notifications.Enums
{
    public enum NotificationGroupCode
    {
        Ungrouped,
        Transactions,
        Expirations,
        OnBoarding,
        OnBoardingFeature,

        [Description("Document Management")]
        DocumentManagementFeature,

        [Description("Preclearance")]
        PreClearanceFeature,
    }
}
