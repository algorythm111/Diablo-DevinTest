using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Notifications
{
    public class RenderedEmail
    {
        public IDictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public IList<EmailAttachment> Attachments { get; set; } = new List<EmailAttachment>();
        public IList<MailAddress> Bccs { get; set; } = new List<MailAddress>();
        public IList<MailAddress> Ccs { get; set; } = new List<MailAddress>();
        public IList<MailAddress> Tos { get; set; } = new List<MailAddress>();
        public MailAddress From { get; set; }
        public MailAddress ReplyTo { get; set; }
        public string Body { get; set; }
        public string Id { get; set; }
        public string Subject { get; set; }
        public string Text { get; set; }

        public RenderedEmail AddToAddress(string email, string name = null)
        {
            return AddToAddress(new MailAddress(email, name));
        }

        public RenderedEmail AddBccAddress(string email, string name = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return this;
            return AddBccAddress(new MailAddress(email, name));
        }

        public RenderedEmail AddToAddress(MailAddress mailAddress)
        {
            if (mailAddress == null) throw new ArgumentNullException(nameof(mailAddress));
            Tos.Add(mailAddress);
            return this;
        }

        public RenderedEmail AddBccAddress(MailAddress mailAddress)
        {
            if (mailAddress == null) throw new ArgumentNullException(nameof(mailAddress));
            Bccs.Add(mailAddress);
            return this;
        }

        public RenderedEmail WithFromAddress(MailAddress mailAddress)
        {
            if (mailAddress == null) throw new ArgumentNullException(nameof(mailAddress));
            From = mailAddress;
            return this;
        }

        public RenderedEmail WithFromAddress(string email, string name)
        {
            return WithFromAddress(new MailAddress(email, name));
        }

        public RenderedEmail WithHtmlContent(string content)
        {
            this.Body = content;
            return this;
        }

        public RenderedEmail WithSubject(string subject)
        {
            this.Subject = subject;
            return this;
        }

        public RenderedEmail WithId(string id)
        {
            this.Id = id;
            return this;
        }
    }
}
