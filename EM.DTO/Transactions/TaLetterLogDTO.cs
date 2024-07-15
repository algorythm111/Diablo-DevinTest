using System;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;

namespace EM.DTO.Transactions
{
    public class TaLetterLogDTO
    {
        public long Id { get; set; }
        public string LetterName { get; set; }
        public string ControlNumber { get; set; }
        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTimeOffset SentDate { get; set; }
        public string StatusCode { get; set; }
        public string RunType { get; set; }
    }
}
