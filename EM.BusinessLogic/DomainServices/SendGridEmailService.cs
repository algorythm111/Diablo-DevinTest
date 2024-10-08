using System;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using EM.Utilities;
using EM.Utilities.Extensions;
using EM.Utilities.Interfaces;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using SendGrid;
using SendGrid.Helpers.Mail;
using SendGrid.Helpers.Reliability;

namespace EM.BusinessLogic.DomainServices
{
    public class SendGridEmailService : IEmailService
    {
        private readonly ILogger<SendGridEmailService> _logger;
        private readonly IEmConfiguration _emConfiguration;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        private readonly ISandboxEmailRepository _sandboxEmailRepository;

        private readonly Lazy<string> _apiKey;
        private readonly Lazy<string> _webHookKey;
        private readonly Lazy<bool> _isSandboxMode;

        public SendGridEmailService(
            ILogger<SendGridEmailService> logger,
            IEmConfiguration emConfiguration,
            ISchemaPropertiesRepository schemaPropertiesRepository,
            ISandboxEmailRepository sandboxEmailRepository
            )
        {
            _logger = logger;
            _emConfiguration = emConfiguration;
            _schemaPropertiesRepository = schemaPropertiesRepository;
            _sandboxEmailRepository = sandboxEmailRepository;

            _apiKey = new Lazy<string>(GetApiKey);
            _webHookKey = new Lazy<string>(GetWebHookKey);
            _isSandboxMode = new Lazy<bool>(GetSandboxMode);
        }

        private bool IsSandboxMode => _isSandboxMode.Value;
        private string ApiKey => _apiKey.Value;
        private string WebHookKey => _webHookKey.Value;

        [Transaction]
        public bool Authorize(HttpRequestHeaders headers, string payload)
        {
            if (!headers.TryGetValues(SendGridRequestValidator.SIGNATURE_HEADER, out var signatureHeaders)) return false;
            if (!headers.TryGetValues(SendGridRequestValidator.TIMESTAMP_HEADER, out var timestampHeaders)) return false;
            if (signatureHeaders == null) return false;
            if (timestampHeaders == null) return false;
            var publicKey = SendGridRequestValidator.ConvertPublicKeyToECDSA(WebHookKey);
            return SendGridRequestValidator.VerifySignature(publicKey, payload, signatureHeaders.FirstOrDefault(), timestampHeaders.FirstOrDefault());
        }

        [Transaction]
        public INotificationWebHookBodyReader GetBodyReader(string body)
        {
            return new SendGridWebhookBodyReader(body, _emConfiguration);
        }

        [Transaction]
        public async Task<bool> SendEmailAsync(RenderedEmail email, CancellationToken ct = default)
        {
            if (IsSandboxMode)
            {
                try
                {
                    await _sandboxEmailRepository.LogSandboxEmailAsync(email, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unable to log sandbox email");
                }
            }

            var msg = ToSendGridMessage(email);

            // Send email
            var sendGridClient = GetConfiguredSendGridClient();
            Response response = await sendGridClient.SendEmailAsync(msg, ct);

            _logger.LogInformation("Received SendGrid response with Status Code {StatusCode}", response.StatusCode);

            if (!IsSuccessful(response))
            {
                await LogResponseError(response);
                return false;
            }

            return true;
        }

        [Trace]
        private bool IsSuccessful(Response response)
        {
            // In sandbox mode expecting to receive a 200 OK response.
            // In non-sandbox mode, expecting to receive a 202 ACCEPTED response.
            // See https://sendgrid.com/docs/for-developers/sending-email/sandbox-mode/

            var success = IsSandboxMode
                ? response.StatusCode == HttpStatusCode.OK
                : response.StatusCode == HttpStatusCode.Accepted;

            return success;
        }

        [Trace]
        private async Task LogResponseError(Response response)
        {
            string content = null;
            try
            {
                content = await response.Body.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while reading the SendGrid response body");
            }

            _logger.LogError("Unexpected response from SendGrid: {StatusCodeStr} {ResponseBody}",
                response.StatusCode.ToString(),
                content?.Truncate(1024, "..."));
        }

        [Trace]
        private SendGridClient GetConfiguredSendGridClient()
        {
            //retry settings are hardcoded for now. Can be moved to config if ever needed. 
            const int noOfRetries = 1;
            TimeSpan minimumBackOff = TimeSpan.FromSeconds(1);
            TimeSpan maximumBackOff = TimeSpan.FromSeconds(10);
            TimeSpan deltaBackOff = TimeSpan.FromSeconds(3);

            var options = new SendGridClientOptions
            {
                ApiKey = ApiKey,
                ReliabilitySettings = new ReliabilitySettings(noOfRetries, minimumBackOff, maximumBackOff, deltaBackOff)
            };

            return new SendGridClient(options);
        }

        [Trace]
        private SendGridMessage ToSendGridMessage(RenderedEmail renderedEmail)
        {
            SendGridMessage msg = new SendGridMessage();

            // Add From address
            msg.SetFrom(ToEmailAddress(renderedEmail.From));

            if (renderedEmail.ReplyTo != null)
            {
                msg.SetReplyTo(ToEmailAddress(renderedEmail.ReplyTo));
            }

            renderedEmail.Tos.ForEach(x => msg.AddTo(ToEmailAddress(x)));
            renderedEmail.Bccs.ForEach(x => ToEmailAddress(x));

            msg.SetSubject(renderedEmail.Subject);

            if (renderedEmail.Body != null)
            {
                msg.HtmlContent = renderedEmail.Body;
            }
            if (renderedEmail.Text != null)
            {
                msg.PlainTextContent = renderedEmail.Text;
            }

            renderedEmail.Attachments.ForEach(a => msg.AddAttachment(ToAttachment(a)));
            renderedEmail.Headers.ForEach((k) => msg.AddHeader(k.Key, k.Value));

            // Sandbox mode setting allows to send email to SendGrid,
            // get a confirmation they received, but doesn't send out the actual email. 
            // See https://sendgrid.com/docs/for-developers/sending-email/sandbox-mode/
            msg.SetSandBoxMode(IsSandboxMode);

            // Add custom args
            msg.AddCustomArg(ConstantProvider.SendGridCustomArgNotificiationId, renderedEmail.Id);
            msg.AddCustomArg(ConstantProvider.SendGridCustomArgOrigin, _emConfiguration.Environment);

            return msg;
        }

        [Trace]
        private EmailAddress ToEmailAddress(MailAddress address)
        {
            var result = new EmailAddress(address.Address);
            if (string.IsNullOrEmpty(address.DisplayName))
            {
                result.Name = address.DisplayName;
            }
            return result;
        }

        [Trace]
        private Attachment ToAttachment(EmailAttachment attach)
        {
            return new Attachment()
            {
                Content = Convert.ToBase64String(attach.Content),
                ContentId = attach.ContentId,
                Disposition = attach.Disposition ?? "inline",
                Type = attach.MediaType,
                Filename = attach.FileName,
            };
        }

        [Trace]
        private bool GetSandboxMode()
        {
            var value = this._schemaPropertiesRepository.GetSchemaPropertyValueByName("SENDGRID_SANDBOXMODE", "ON");

            _logger.LogInformation("Using SendGrid with sandbox mode {value}", value);

            var result = "ON".Equals(value, StringComparison.InvariantCultureIgnoreCase);
            return result;
        }

        [Trace]
        private string GetApiKey()
        {
            var apiKey = _schemaPropertiesRepository.GetSchemaPropertyValueByName("SENDGRID_APIKEY");

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogError("The SENDGRID_APIKEY schema property is missing or invalid. Emails will not be sent.");
            }

            return apiKey;
        }

        [Trace]
        private string GetWebHookKey()
        {
            string webHookKey = _schemaPropertiesRepository.GetSchemaPropertyValueByName("SENDGRID_WEBHOOK_KEY");

            if (string.IsNullOrWhiteSpace(webHookKey))
            {
                _logger.LogError("The SENDGRID_WEBHOOK_KEY schema property is missing or invalid. SendGrid WebHooks will not be processed.");
            }

            return webHookKey;
        }
    }
}
