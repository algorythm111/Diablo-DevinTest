using EM.Utilities;
using EM.Utilities.Extensions;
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

        public SendGridWebhookBodyReader(string body)
        {
            _body = new Lazy<JArray>(() => JArray.Parse(body));
            _bodyReader = new Lazy<List<INotificationWebHookEventReader>>(() => _body.Value.Select(x => new SendGridNotificationWebHookEventReader(x) as INotificationWebHookEventReader).ToList());
        }

        public List<INotificationWebHookEventReader> GetNotificationWebHookEventReaders()
        {
            return _bodyReader.Value;
        }

        private class SendGridNotificationWebHookEventReader : INotificationWebHookEventReader
        {
            private readonly JToken _body;

            public SendGridNotificationWebHookEventReader(JToken body)
            {
                _body = body;
            }

            [Transaction]
            public NotificationWebhookEventType? GetEventType()
            {
                switch (_body["event"].ToString().ToLower())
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
            public string GetNotificationId()
            {
                string x = _body[ConstantProvider.SendGridCustomArgNotificiationId]?.ToString();
                return x;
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
