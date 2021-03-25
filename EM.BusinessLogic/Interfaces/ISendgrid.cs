using EM.BusinessLogic.Notifications;
using EM.Utilities.Interfaces;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface ISendgrid
    {
        Task<bool> SendEmail(string email, RenderedEmail renderedEmail, Dictionary<string, string> certentCustomArgsDictionary, string sendgridApiKey, string emailSenderFromAddress, string emailSenderDisplayName, string emailSenderBccAddress, Dictionary<string, string> headers = null);
        Task<bool> SendSingleEmailToMultipleRecipients(IEnumerable<string> emails, RenderedEmail renderedEmail, Dictionary<string, string> certentCustomArgsDictionary, string sendgridApiKey, string emailSenderFromAddress, string emailSenderDisplayName, string emailSenderBccAddress, Dictionary<string, string> headers = null);
        bool Authorize(HttpRequestHeaders headers, string payload, string sendgridWebhookKey);
        INotificationWebHookBodyReader GetBodyReader(string body);
    }
}
