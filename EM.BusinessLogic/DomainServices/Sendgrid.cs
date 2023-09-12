using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Notifications;
using EM.Utilities.Extensions;
using EM.Utilities.Interfaces;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using SendGrid;
using SendGrid.Helpers.Mail;
using SendGrid.Helpers.Reliability;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
//using SendGrid.Helpers.EventWebhook;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace EM.BusinessLogic.DomainServices
{
    public class Sendgrid : ISendgrid
    {
        private readonly ILogger<Sendgrid> logger;
        private readonly IEmConfiguration _emConfiguration;

        public Sendgrid(ILogger<Sendgrid> logger, IEmConfiguration emConfiguration)
        {
            _emConfiguration = emConfiguration;
            this.logger = logger;
        }

        [Transaction]
        public bool Authorize(HttpRequestHeaders headers, string payload, string sendgridWebhookKey)
        {
            if (!headers.TryGetValues(SendgridRequestValidator.SIGNATURE_HEADER, out var signatureHeaders)) return false;
            if (!headers.TryGetValues(SendgridRequestValidator.TIMESTAMP_HEADER, out var timestampHeaders)) return false;
            if (signatureHeaders == null) return false;
            if (timestampHeaders == null) return false;
            var publicKey = SendgridRequestValidator.ConvertPublicKeyToECDSA(sendgridWebhookKey);
            return SendgridRequestValidator.VerifySignature(publicKey, payload, signatureHeaders.FirstOrDefault(), timestampHeaders.FirstOrDefault());
        }

        [Transaction]
        public INotificationWebHookBodyReader GetBodyReader(string body)
        {
            return new SendGridWebhookBodyReader(body, _emConfiguration);
        }

        [Transaction]
        public async Task<bool> SendEmail(
            IEnumerable<string> emails,
            RenderedEmail renderedEmail,
            Dictionary<string, string> certentCustomArgsDictionary,
            string sendgridApiKey,
            string emailSenderFromAddress,
            string emailSenderDisplayName,
            string emailSenderBccAddress,
            Dictionary<string, string> headers = null)
        {
            if (emails == null || !emails.Any())
            {
                logger.LogError("SendEmail: emails is empty - {emails}", emails);
                return false;
            }

            SendGridMessage msg = null;
            var from = new EmailAddress(emailSenderFromAddress, emailSenderDisplayName);
            if (emails.Count() > 1)
            {
                var toAddresses = emails.Select(email => new EmailAddress(email)).ToList();
                msg = MailHelper.CreateSingleEmailToMultipleRecipients(from, toAddresses, renderedEmail.Subject, renderedEmail.Body, renderedEmail.Body);
            }
            else
            {
                var toAddress = new EmailAddress(emails.Single());
                msg = MailHelper.CreateSingleEmail(from, toAddress, renderedEmail.Subject, renderedEmail.Body, renderedEmail.Body);
            }

            AddAttachments(msg, renderedEmail.Attachments);
            SetMessageOptions(msg, certentCustomArgsDictionary, emailSenderBccAddress, headers);
            
            var sendGridClient = GetConfiguredSendgridClient(sendgridApiKey);

            logger.LogDebug("Sending email to SendGrid...");
            Response response = await sendGridClient.SendEmailAsync(msg).ConfigureAwait(false);

            var statusCode = response.StatusCode;
            logger.LogInformation("Received SendGrid response with Status Code {StatusCodeStr}", statusCode.ToString());

            // expecting to receive a 202 Accepted response (as opposed to the 200 OK response that is returned for successful sandbox requests)
            var success = statusCode == HttpStatusCode.Accepted;
            if (!success)
            {
                string content = "";
                try
                {
                    content = response.Body.ReadAsStringAsync().Result;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while reading the SendGrid response body");
                }

                logger.LogError("Unexpected response from SendGrid: {StatusCodeStr} {ResponseBody}",
                    statusCode.ToString(),
                    content?.Truncate(1024, "..."));
            }

            return success;
        }

        [Trace]
        private void AddAttachments(SendGridMessage sendGridMessage, IEnumerable<EmailAttachment> mergeAttachments)
        {
            if (mergeAttachments == null || !mergeAttachments.Any())
            {
                // The SendGrid's attachments array, when used, must have at least one attachment.
                return;
            }

            var attachments = mergeAttachments.Select(x => new Attachment()
            {
                Content = Convert.ToBase64String(x.Content),
                ContentId = x.ContentId,
                Disposition = "inline",
                Type = x.MediaType,
                Filename = x.FileName,
            });

            sendGridMessage.AddAttachments(attachments);
        }

        [Trace]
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

        [Trace]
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
