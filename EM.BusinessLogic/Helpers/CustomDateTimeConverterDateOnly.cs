using Newtonsoft.Json.Converters;

namespace EM.BusinessLogic.Helpers
{
    public class CustomDateTimeConverterDateOnly : IsoDateTimeConverter
    {
        public CustomDateTimeConverterDateOnly()
        {
            DateTimeFormat = "yyyy'-'MM'-'dd";
        }
    }
}
