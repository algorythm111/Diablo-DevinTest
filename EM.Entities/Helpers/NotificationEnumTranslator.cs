using EM.BusinessLogic.Notifications.Enums;
using System;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class NotificationEnumTranslator
    {
        //notification_queue_state.queuestatecode
        [Transaction]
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
            if (trimmedQueueState == "PROCESSING") return NotificationQueueState.Processing;
            throw new ArgumentException("Cannot translate " + queueState + " to a NotificationQueueState enum");
        }

        [Transaction]
        public string TranslateNotificationQueueState(NotificationQueueState code)
        {
            if (code == NotificationQueueState.Queued) return "Queued";
            if (code == NotificationQueueState.Delayed) return "Delayed";
            if (code == NotificationQueueState.Ready) return "Ready";
            if (code == NotificationQueueState.Retry) return "Retry";
            if (code == NotificationQueueState.Failed) return "Failed";
            if (code == NotificationQueueState.Sent) return "Sent";
            if (code == NotificationQueueState.Immediate) return "Immediate";
            if (code == NotificationQueueState.Processing) return "Processing";
            throw new ArgumentException("Cannot translate NotificationQueueState enum to code.");
        }

        [Transaction]
        public bool TryTranslateNotificationQueueState(NotificationQueueState state, out string code)
        {
            code = null;
            if (state == NotificationQueueState.Queued) code = "Queued";
            if (state == NotificationQueueState.Delayed) code = "Delayed";
            if (state == NotificationQueueState.Ready) code = "Ready";
            if (state == NotificationQueueState.Retry) code = "Retry";
            if (state == NotificationQueueState.Failed) code = "Failed";
            if (state == NotificationQueueState.Sent) code = "Sent";
            if (state == NotificationQueueState.Immediate) code = "Immediate";
            if (state == NotificationQueueState.Processing) code = "Processing";
            return !string.IsNullOrWhiteSpace(code);
        }

        //notification_tracking_state.trackingstatecode
        [Transaction]
        public NotificationTrackingState TranslateNotificationTrackingState(string code)
        {
            throw new ArgumentException("Cannot translate " + code + " to a NotificationTrackingState enum");
        }
        
        [Transaction]
        public string TranslateNotificationTrackingState(NotificationTrackingState? code)
        {
            throw new ArgumentException("Cannot translate NotificationTrackingState enum to code.");
        }

        [Transaction]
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

        [Transaction]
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

        [Transaction]
        public string TranslateNotificationTypeCode(NotificationTypeCode notificationTypeCode)
        {
            var type = typeof(NotificationTypeCode);
            if (!Enum.IsDefined(type, notificationTypeCode))
            {
                throw new ArgumentException($"Enumeration value is not defined (Type: {type.Name}, Integer Value: {(int)notificationTypeCode})", nameof(notificationTypeCode));
            }
            return Enum.GetName(type, notificationTypeCode);
        }

        [Transaction]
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

        [Transaction]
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


