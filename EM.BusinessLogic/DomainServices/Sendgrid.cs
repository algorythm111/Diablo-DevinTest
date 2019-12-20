using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using SendGrid;
using SendGrid.Helpers.Mail;
using SendGrid.Helpers.Reliability;

namespace EM.BusinessLogic.DomainServices
{
    public class Sendgrid : ISendgrid
    {
        public async Task<bool> SendEmail(string email, RenderedEmail renderedEmail, Dictionary<string, string> certentCustomArgsDictionary, string sendgridApiKey, string emailSenderFromAddress, string emailSenderDisplayName, string emailSenderBccAddress)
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
                if (!string.IsNullOrEmpty(emailSenderBccAddress) && emailSenderBccAddress!= "OFF")
                {
                    msg.AddBcc(new EmailAddress(emailSenderBccAddress));
                }

                msg.AddCustomArgs(certentCustomArgsDictionary);

               //TECHDEBT: Make sure this is controlled per environment and per partner
                msg.AddHeader("X-GlobalRelay-MsgType", "TDA-CERTENT");

                Response response = client.SendEmailAsync(msg).Result;

                if (response.StatusCode == HttpStatusCode.Accepted)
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
