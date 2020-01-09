using System;

namespace EM.DTO.Communications
{
    public class NotificationPreferenceDTO
    {
        public int Id { get; set; }

        public bool NotificationsEnabled { get; set; }

        public string DefaultFromAddress { get; set; }

        public bool EnableSendToParticipant { get; set; }

        public bool EnableSendToRole { get; set; }

        public bool EnableSendToEmail { get; set; }

    }
}