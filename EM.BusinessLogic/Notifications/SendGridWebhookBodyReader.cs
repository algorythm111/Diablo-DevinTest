using EM.Utilities;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Notifications
{
    public class SendGridWebhookBodyReader : INotificationWebHookBodyReader
    {
        private readonly Lazy<List<SendGridBody>> _body;
        private readonly Lazy<List<INotificationWebHookEventReader>> _bodyReader;

        public SendGridWebhookBodyReader(string body)
        {
            _body = new Lazy<List<SendGridBody>>(() =>
            {
                return JsonConvert.DeserializeObject<List<SendGridBody>>(body);
            });
            _bodyReader = new Lazy<List<INotificationWebHookEventReader>>(() => _body.Value.Select(x => new SendGridNotificationWebHookEventReader(x) as INotificationWebHookEventReader).ToList());
        }

        public List<INotificationWebHookEventReader> GetNotificationWebHookEventReaders()
        {
            return _bodyReader.Value;
        }

        private class SendGridNotificationWebHookEventReader : INotificationWebHookEventReader
        {
            private readonly SendGridBody _body;

            public SendGridNotificationWebHookEventReader(SendGridBody body)
            {
                _body = body;
            }

            [Transaction]
            public string GetMessage()
            {
                switch (_body.Event.ToLower())
                {
                    case "processed":
                        return "Email queued";
                    case "dropped":
                        return "Invalid email request";
                    case "delivered":
                        return "Email delivered";
                    case "deferred":
                        return "Email rejected by recipient server";
                    case "bounce":
                        return "Email bounced";
                    case "blocked":
                        return "Email request blocked by recipient server";
                    default:
                        return null;
                }
            }

            [Transaction]
            public string GetNotificationId()
            {
                string x = null;
                _body.CustomArgs?.TryGetValue(ConstantProvider.SendGridCustomArgNotificiationId, out x);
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
