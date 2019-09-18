namespace EM.DTO.Notifications
{
    public class NotificationTokenAttemptResultDTO
    {
        public bool Collision { get; set; }
        public bool EquityHolderHasValidTokens { get; set; }
        public bool Successful { get; set; }
        public bool TokenExists { get; set; }
        public bool TokenValid { get; set; }
        public string TokenValidity { get; set; } //enum
    }
}
