namespace EM.DTO.Notifications
{
    public class NotificationTokenDTO
    {
        public int? EquityHolderId { get; set; }
        public string NotificationGroupCode { get; set; } //enum
        public string TokenValue { get; set; }
    }
}
