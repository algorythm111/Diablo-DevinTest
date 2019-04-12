using System;

namespace EM.DTO.ESPP
{
    public class ESPPNotificationPreferenceDTO
    {
        public int NotificationPreferenceId { get; set; }

        public int CompanyId { get; set; }

        public int RoleId { get; set; }

        public bool NotificationsEnabled { get; set; }

        public string DefaultFromAddress { get; set; }

        public bool EnableSendToParticipant { get; set; }

        public bool EnableSendToRole { get; set; }

        public bool EnableSendToEmail { get; set; }

        public DateTime? LastModDateTime { get; set; }

        public int? LastModUserId { get; set; }
        
    }
}
