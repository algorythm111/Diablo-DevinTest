using System;
using System.Web;

namespace EM.BusinessLogic.Merge
{
    public class TagValue
    {
        public string Text { get; }
        public byte[] ImageBytes { get; }
        public string MediaType { get; }
        public Exception Exception { get; }
        public bool IsDefault { get; private set; }

        public Lazy<string> HtmlEncodedText { get; }

        public TagValue(Exception Exception)
        {
            this.Exception = Exception;
        }

        public TagValue(string value) : this(null, null, value)
        {
        }

        public TagValue(byte[] imageBytes, string mediaType, string imageDescription)
        {
            ImageBytes = imageBytes;
            Text = imageDescription;
            MediaType = mediaType;

            // do not encode default value
            HtmlEncodedText = new Lazy<string>(() => IsDefault ? Text : HttpUtility.HtmlEncode(Text));
        }

        public bool HasImage => ImageBytes != null && ImageBytes.Length > 0;
        public bool HasText => Text != null;
        public bool HasValue => HasText || HasImage;

        public static TagValue Empty => new TagValue(string.Empty);
        public static TagValue Null => new TagValue((string)null);

        public static TagValue Default(string defaultValue)
        {
            return new TagValue(defaultValue)
            {
                IsDefault = true
            };
        }
    }
}
