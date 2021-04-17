using System.Net.Mime;

namespace EM.BusinessLogic.Notifications
{
    public class EmailAttachment
    {
        public string FileName { get; set; }
        public string ContentId { get; set; }
        public ContentType ContentType { get; set; }
        public byte[] Content { get; set; } = new byte[] { };
    }
}
