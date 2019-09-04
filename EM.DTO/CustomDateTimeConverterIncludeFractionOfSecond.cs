using Newtonsoft.Json.Converters;

namespace EM.DTO
{
    public class CustomDateTimeConverterIncludeFractionOfSecond : IsoDateTimeConverter
    {
        public CustomDateTimeConverterIncludeFractionOfSecond()
        {
            DateTimeFormat = "MM/dd/yyyy HH:mm:ss.fffffffK";
        }
    }
}
