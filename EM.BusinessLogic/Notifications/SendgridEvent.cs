using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace EM.BusinessLogic.Notifications
{
    public class SendgridEvent
    {
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("timestamp")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        public DateTimeOffset? Timestamp { get; set; }
        [JsonProperty("smtpid")]
        public string SmtpId { get; set; }
        [JsonProperty("event")]
        public string Event { get; set; }
        [JsonProperty("category")]
        public string[] Category { get; set; }
        [JsonProperty("sg_event_id")]
        public string SgEventId { get; set; }
        [JsonProperty("sg_message_id")]
        public string SgMessageId { get; set; }
        [JsonProperty("response")]
        public string Response { get; set; }
        [JsonProperty("attempt")]
        public string Attempt { get; set; }
        [JsonProperty("useragent")]
        public string UserAgent { get; set; }
        [JsonProperty("ip")]
        public string Ip { get; set; }
        [JsonProperty("url")]
        public string Url { get; set; }
        [JsonProperty("reason")]
        public string Reason { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("asm_group_id")]
        public int AsmGroupId { get; set; }
    }
}
