using EM.BusinessLogic.TokenStore.Enums;

namespace EM.BusinessLogic.Notifications
{
    public class NotificationTokenAttemptResult
    {
        public bool Collision { get; set; }
        public bool EquityHolderHasValidTokens { get; set; }
        public bool Successful { get; set; }
        public bool TokenExists { get; set; }
        public bool TokenValid { get; set; }
        public TokenValidity TokenValidity { get; set; }
    }
}
