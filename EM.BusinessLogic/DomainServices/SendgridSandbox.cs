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

namespace EM.BusinessLogic.DomainServices
{
    public class SendgridSandbox : ISendgrid
    {
        [Transaction]
        public async Task<bool> SendEmail(string email, RenderedEmail renderedEmail, Dictionary<string, string> certentCustomArgsDictionary, string sendgridApiKey, string emailSenderFromAddress, string emailSenderDisplayName, string emailSenderBccAddress, Dictionary<string, string> headers = null)
        {
            var toAddress = new EmailAddress(email);

            //retry settings are hardcoded for now. Can be moved to config if ever needed. 
            var noOfRetries = 1;
            var options = new SendGridClientOptions
            {
                ApiKey = sendgridApiKey,
                ReliabilitySettings = new ReliabilitySettings(noOfRetries, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(3))
            };
            var client = new SendGridClient(options);
            var from = new EmailAddress(emailSenderFromAddress, emailSenderDisplayName);
            var msg = MailHelper.CreateSingleEmail(from, toAddress, renderedEmail.Subject, renderedEmail.Body, renderedEmail.Body);
            if (!string.IsNullOrWhiteSpace(emailSenderBccAddress))
            {
                msg.AddBcc(new EmailAddress(emailSenderBccAddress));
            }

            //enabling sandbox mode. This setting allows us to send email to sendgrid, get a confirmation they recieved but doesn't send out actual email. 
            //https://sendgrid.com/docs/for-developers/sending-email/sandbox-mode/
            msg.SetSandBoxMode(true);

            msg.AddCustomArgs(certentCustomArgsDictionary);

            if (headers != null && headers.Any())
            {
                msg.AddHeaders(headers);
            }

            //Adding the email details to database log . No reference to EM.Entites in EM.Business Logic, so logging the information in the caller
            Response response = client.SendEmailAsync(msg).Result;
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
