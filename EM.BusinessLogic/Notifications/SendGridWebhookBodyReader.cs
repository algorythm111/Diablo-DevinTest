using EM.Utilities;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Notifications
{
    public class SendGridWebhookBodyReader : IWebHookBodyReader
    {
        private readonly Lazy<SendGridBody> _body;
        public SendGridWebhookBodyReader(string body)
        {
            _body = new Lazy<SendGridBody>(() => JsonConvert.DeserializeObject<SendGridBody>(body));
        }

        [Transaction]
        public string GetMessage()
        {
            switch (_body.Value.Event.ToLower())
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
            _body.Value.CustomArgs?.TryGetValue(ConstantProvider.SendGridCustomArgNotificiationId, out x);
            return x;
        }

        private class SendGridBody
        {
            [JsonProperty("email")]
            public string Email { get; set; }
            [JsonProperty("timestamp")]
            public DateTimeOffset Timestamp { get; set; }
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
