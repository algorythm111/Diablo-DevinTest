using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Notifications;
using SendGrid;
using SendGrid.Helpers.Mail;
using SendGrid.Helpers.Reliability;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using NewRelic.Api.Agent;
using System.Net.Http.Headers;
using SendGrid.Helpers.EventWebhook;

namespace EM.BusinessLogic.DomainServices
{
    public class SendgridSandbox : ISendgrid
    {
        public bool Authorize(HttpRequestHeaders headers, string payload)
        {
            if (!headers.TryGetValues(RequestValidator.SIGNATURE_HEADER, out var signatureHeaders)) return false;
            if (!headers.TryGetValues(RequestValidator.TIMESTAMP_HEADER, out var timestampHeaders)) return false;
            if (signatureHeaders == null) return false;
            if (timestampHeaders == null) return false;
            RequestValidator validator = new RequestValidator();
            var publicKey = validator.ConvertPublicKeyToECDSA("MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE5+1KR9wT12hsLp7+XOl37SMhFOqhpdMddteBo0WzWYzmSUfwmMV53XlXgYmScKCDgnkYO074hC7Gs2DXt6oJUQ==");
            return validator.VerifySignature(publicKey, payload, signatureHeaders.FirstOrDefault(), timestampHeaders.FirstOrDefault());
        }

        [Transaction]
        public async Task<bool> SendEmail(string email, RenderedEmail renderedEmail, Dictionary<string, string> certentCustomArgsDictionary, string sendgridApiKey, string emailSenderFromAddress, string emailSenderDisplayName, string emailSenderBccAddress, Dictionary<string, string> headers = null)
        {
            var toAddress = new EmailAddress(email);
            var from = new EmailAddress(emailSenderFromAddress, emailSenderDisplayName);
            var msg = MailHelper.CreateSingleEmail(from, toAddress, renderedEmail.Subject, renderedEmail.Body, renderedEmail.Body);
            //enabling sandbox mode. This setting allows us to send email to sendgrid, get a confirmation they recieved but doesn't send out actual email. 
            //https://sendgrid.com/docs/for-developers/sending-email/sandbox-mode/
            msg.SetSandBoxMode(true);
            SetMessageOptions(msg, certentCustomArgsDictionary, emailSenderBccAddress, headers);

            //Adding the email details to database log . No reference to EM.Entites in EM.Business Logic, so logging the information in the caller
            Response response = await GetConfiguredSendgridClient(sendgridApiKey).SendEmailAsync(msg).ConfigureAwait(false);
            return response.StatusCode == HttpStatusCode.OK;
        }

        public async Task<bool> SendSingleEmailToMultipleRecipients(IEnumerable<string> emails, RenderedEmail renderedEmail, Dictionary<string, string> certentCustomArgsDictionary, string sendgridApiKey, string emailSenderFromAddress, string emailSenderDisplayName, string emailSenderBccAddress, Dictionary<string, string> headers = null)
        {
            if (emails == null || !emails.Any())
            {
                return false;
            }
            var toAddresses = emails.Select(email => new EmailAddress(email)).ToList();
            var from = new EmailAddress(emailSenderFromAddress, emailSenderDisplayName);
            var msg = MailHelper.CreateSingleEmailToMultipleRecipients(from, toAddresses, renderedEmail.Subject, renderedEmail.Body, renderedEmail.Body);
            //enabling sandbox mode. This setting allows us to send email to sendgrid, get a confirmation they recieved but doesn't send out actual email. 
            //https://sendgrid.com/docs/for-developers/sending-email/sandbox-mode/
            msg.SetSandBoxMode(true);
            SetMessageOptions(msg, certentCustomArgsDictionary, emailSenderBccAddress, headers);

            //Adding the email details to database log . No reference to EM.Entites in EM.Business Logic, so logging the information in the caller
            Response response = await GetConfiguredSendgridClient(sendgridApiKey).SendEmailAsync(msg).ConfigureAwait(false);
            return response.StatusCode == HttpStatusCode.OK;
        }

        private SendGridClient GetConfiguredSendgridClient(string sendgridApiKey)
        {
            //retry settings are hardcoded for now. Can be moved to config if ever needed. 
            var noOfRetries = 1;

            var options = new SendGridClientOptions
            {
                ApiKey = sendgridApiKey,
                ReliabilitySettings = new ReliabilitySettings(noOfRetries, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(3))
            };
            return new SendGridClient(options);
        }

        private void SetMessageOptions(SendGridMessage msg, Dictionary<string, string> certentCustomArgsDictionary, string emailSenderBccAddress, Dictionary<string, string> headers = null)
        {
            if (!string.IsNullOrWhiteSpace(emailSenderBccAddress))
            {
                msg.AddBcc(new EmailAddress(emailSenderBccAddress));
            }

            msg.AddCustomArgs(certentCustomArgsDictionary);

            if (headers != null && headers.Any())
            {
                msg.AddHeaders(headers);
            }
        }
    }
}
