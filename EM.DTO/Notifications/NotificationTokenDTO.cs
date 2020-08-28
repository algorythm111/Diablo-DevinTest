namespace EM.DTO.Notifications
{
    public class NotificationTokenDTO
    {
        public decimal? EntityId { get; set; }
        public string NotificationQueueType { get; set; } //enum
        public string NotificationTypeCode { get; set; } //enum
        public string TokenValue { get; set; }
    }
}
