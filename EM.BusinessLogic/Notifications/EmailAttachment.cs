using System.Net.Mime;

namespace EM.BusinessLogic.Notifications
{
    public class EmailAttachment
    {
        public byte[] Content { get; set; }
        public ContentType ContentType { get; set; }
        public string ContentId { get; set; }
        public string Name { get; set; }
    }
}
