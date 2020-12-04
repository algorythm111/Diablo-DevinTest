using System;
using System.Globalization;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using NewRelic.Api.Agent;

namespace EM.Services.Helpers
{
    /// <summary>
    /// De-UTC-ify the output dates to make angular not "help" us with an offset. This is ugly.
    /// </summary>
    public class HackyTimezoneConverter : DateTimeConverterBase
    {
        /// <summary>
        /// Write out the date with time hacked off
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="value"></param>
        /// <param name="serializer"></param>
        [Transaction]
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {        
            var dateObject = value.ToDateTime();
            if (dateObject.Hour == 0 && dateObject.Minute == 0 && dateObject.Second == 0)
            {
                var dateString = dateObject.ToShortDateString();
                writer.WriteValue(dateString);
            }
            else
            {
                var dateString = dateObject.ToString(CultureInfo.InvariantCulture);
                writer.WriteValue(dateString);
            }
            
        }

        /// <summary>
        /// Read the date with time hacked off
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="objectType"></param>
        /// <param name="existingValue"></param>
        /// <param name="serializer"></param>
        /// <returns></returns>
        [Transaction]
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if(objectType == typeof(DateTimeOffset) || objectType == typeof(DateTimeOffset?))
            {
                return reader.Value.ToDateTimeOffset();
            }

            var dateObject = reader.Value.ToDateTime();
            return dateObject.Date;
        }
    }
}