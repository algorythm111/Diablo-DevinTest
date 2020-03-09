using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Notifications.Enums;

namespace EM.Entities.Helpers
{
    public class NotificationEnumTranslator
    {
        //notification_queue_state.queuestatecode
        public NotificationQueueState TranslateNotificationQueueState(string queueState)
        {
            string trimmedQueueState = queueState.ToUpper().Trim();
            if (trimmedQueueState == "QUEUED") return NotificationQueueState.Queued;
            if (trimmedQueueState == "DELAYED") return NotificationQueueState.Delayed;
            if (trimmedQueueState == "READY") return NotificationQueueState.Ready;
            if (trimmedQueueState == "RETRY") return NotificationQueueState.Retry;
            if (trimmedQueueState == "FAILED") return NotificationQueueState.Failed;
            if (trimmedQueueState == "SENT") return NotificationQueueState.Sent;
            if (trimmedQueueState == "IMMEDIATE") return NotificationQueueState.Immediate;
            throw new ArgumentException("Cannot translate " + queueState + " to a NotificationQueueState enum");
        }
        public string TranslateNotificationQueueState(NotificationQueueState code)
        {
            if (code == NotificationQueueState.Queued) return "Queued";
            if (code == NotificationQueueState.Delayed) return "Delayed";
            if (code == NotificationQueueState.Ready) return "Ready";
            if (code == NotificationQueueState.Retry) return "Retry";
            if (code == NotificationQueueState.Failed) return "Failed";
            if (code == NotificationQueueState.Sent) return "Sent";
            if (code == NotificationQueueState.Immediate) return "Immediate";
            throw new ArgumentException("Cannot translate NotificationQueueState enum to code.");
        }

        //notification_tracking_state.trackingstatecode
        public NotificationTrackingState TranslateNotificationTrackingState(string code)
        {
            throw new ArgumentException("Cannot translate " + code + " to a NotificationTrackingState enum");
        }
        public string TranslateNotificationTrackingState(NotificationTrackingState? code)
        {
            throw new ArgumentException("Cannot translate NotificationTrackingState enum to code.");
        }

        public NotificationTypeCode TranslateNotificationTypeCode(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                string trimmedNotificationCode = code.Trim();
                var type = typeof(NotificationTypeCode);
                foreach (var enumValue in Enum.GetValues(type).OfType<NotificationTypeCode>())
                {
                    if (Enum.GetName(type, enumValue).Equals(trimmedNotificationCode, StringComparison.InvariantCultureIgnoreCase))
                    {
                        return enumValue;
                    }
                }
            }
            throw new ArgumentException($"Cannot translate {code ?? "null"} to notification type code enumeration");
        }

        public bool TryTranslateNotificationTypeCode(string code, out NotificationTypeCode? notificationTypeCode)
        {
            notificationTypeCode = null;
            if (!string.IsNullOrWhiteSpace(code))
            {
                string trimmedtypeCode = code.Trim();
                var type = typeof(NotificationTypeCode);
                foreach (var enumValue in Enum.GetValues(type).OfType<NotificationTypeCode>())
                {
                    if (Enum.GetName(type, enumValue).Equals(trimmedtypeCode, StringComparison.InvariantCultureIgnoreCase))
                    {
                        notificationTypeCode = enumValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public string TranslateNotificationTypeCode(NotificationTypeCode notificationTypeCode)
        {
            var type = typeof(NotificationTypeCode);
            if (!Enum.IsDefined(type, notificationTypeCode))
            {
                throw new ArgumentException($"Enumeration value is not defined (Type: {type.Name}, Integer Value: {(int)notificationTypeCode})", nameof(notificationTypeCode));
            }
            return Enum.GetName(type, notificationTypeCode);
        }

        public NotificationGroupCode TranslateNotificationGroupCode(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                string trimmedNotificationCode = code.Trim();
                var type = typeof(NotificationGroupCode);
                foreach (var enumValue in Enum.GetValues(type).OfType<NotificationGroupCode>())
                {
                    if (Enum.GetName(type, enumValue).Equals(trimmedNotificationCode, StringComparison.InvariantCultureIgnoreCase))
                    {
                        return enumValue;
                    }
                }
            }
            throw new ArgumentException($"Cannot translate {code ?? "null"} to notification group code enumeration");
        }

        public string TranslateNotificationGroupCode(NotificationGroupCode typeCode)
        {
            var type = typeof(NotificationGroupCode);
            if (!Enum.IsDefined(type, typeCode))
            {
                throw new ArgumentException($"Enumeration value is not defined (Type: {type.Name}, Integer Value: {(int)typeCode})", nameof(typeCode));
            }
            return Enum.GetName(type, typeCode);
        }
    }
}


