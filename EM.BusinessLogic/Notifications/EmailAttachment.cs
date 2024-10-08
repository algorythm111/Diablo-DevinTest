namespace EM.BusinessLogic.Notifications
{
    public class EmailAttachment
    {
        public string FileName { get; set; }
        public string ContentId { get; set; }
        public string MediaType { get; set; }

        /// <summary>
        /// The Content-Disposition can be either <c>"inline"</c> or <c>"attachment"</c>.
        /// <list type="bullet">
        /// <item>inline</item>
        /// <description> - means that the attachment should be automatically displayed when the message is displayed.</description>
        /// <item>attachment</item>
        /// <description> - not displayed automatically and requires some form of action from the user to open it.</description>
        /// </list>
        /// </summary>
        public string Disposition { get; set; }
        public byte[] Content { get; set; } = new byte[] { };
    }
}
