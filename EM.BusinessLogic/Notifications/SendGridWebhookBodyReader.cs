using EM.Utilities;
using EM.Utilities.Extensions;
using EM.Utilities.Interfaces;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Notifications
{
    public class SendGridWebhookBodyReader : INotificationWebHookBodyReader
    {
        private readonly Lazy<JArray> _body;
        private readonly Lazy<List<INotificationWebHookEventReader>> _bodyReader;
        private readonly IEmConfiguration _emConfiguration;

        public SendGridWebhookBodyReader(string body, IEmConfiguration emConfiguration)
        {
            _body = new Lazy<JArray>(() => JArray.Parse(body));
            _bodyReader = new Lazy<List<INotificationWebHookEventReader>>(() => _body.Value.Select(x => new SendGridNotificationWebHookEventReader(x) as INotificationWebHookEventReader).ToList());
            _emConfiguration = emConfiguration;
        }

        [Transaction]
        public List<INotificationWebHookEventReader> GetNotificationWebHookEventReaders()
        {
            return _bodyReader.Value.Where(x => x.GetOrigin() == _emConfiguration.Environment).ToList();
        }

        private class SendGridNotificationWebHookEventReader : INotificationWebHookEventReader
        {
            private readonly JToken _body;

            public SendGridNotificationWebHookEventReader(JToken body)
            {
                _body = body;
            }

            [Transaction]
            public string GetEmail()
            {
                return _body["email"].ToString();
            }

            [Transaction]
            public NotificationWebhookEventType? GetEventType()
            {
                switch (this.GetRawEventType().ToLower())
                {
                    case "processed":
                        return NotificationWebhookEventType.Processed;
                    case "dropped":
                        return NotificationWebhookEventType.Dropped;
                    case "delivered":
                        return NotificationWebhookEventType.Delivered;
                    case "deferred":
                        return NotificationWebhookEventType.Deferred;
                    case "bounce":
                        return NotificationWebhookEventType.Bounce;
                    case "blocked":
                        return NotificationWebhookEventType.Blocked;
                    default:
                        return null;
                }
            }

            [Transaction]
            public string GetOrigin()
            {
                return _body[ConstantProvider.SendGridCustomArgOrigin]?.ToString();
            }

            [Transaction]
            public string GetNotificationId()
            {
                return _body[ConstantProvider.SendGridCustomArgNotificiationId]?.ToString();
            }

            [Transaction]
            public string GetRaw()
            {
                return _body.ToString();
            }

            [Transaction]
            public string GetRawEventType()
            {
                return _body["event"]?.ToString();
            }

            [Transaction]
            public DateTimeOffset GetEventTimestamp()
            {
                double eventTimestamp = _body["timestamp"]?.ToDouble() ?? 0;
                if (eventTimestamp == 0)
                {
                    return DateTimeOffset.MinValue;
                }

                DateTimeOffset dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(eventTimestamp).ToLocalTime();
                return dateTime;
            }
        }

        private class SendGridBody
        {
            [JsonProperty("email")]
            public string Email { get; set; }
            [JsonProperty("timestamp")]
            public long Timestamp { get; set; }
            [JsonProperty("event")]
            public string Event { get; set; } // The event type
            [JsonProperty("reason")]
            public string Reason { get; set; } // any sort of error response returned by receiving server
            [JsonProperty("response")]
            public string Response { get; set; } // full http response from receiving server
            [JsonProperty("type")]
            public string Type { get; set; } // hard bounce = bounce, block = blocked
            [JsonProperty("custom_args")]
            public Dictionary<string, string> CustomArgs { get; set; } // Custom data sent with email
        }
    }
}
