using System.ComponentModel;

namespace EM.BusinessLogic.Notifications.Enums
{
    public enum NotificationGroupCode
    {
        Ungrouped = 0,
        Transactions = 10,
        Expirations = 11,
        OnBoarding = 70,
        OnBoardingFeature = 90,

        [Description("Document Management")]
        DocumentManagementFeature = 91,

        [Description("Preclearance")]
        PreClearanceFeature = 110,
    }
}
