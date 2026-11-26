using MailKit.Net.Smtp;
using MimeKit;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models.Mails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Services
{
    public class EmailService : IEmailService
    {
        private ISurveyQCStateManager _surveyQCStateManager;

        public EmailService(ISurveyQCStateManager surveyQCStateManager) 
        {
            _surveyQCStateManager = surveyQCStateManager;
        }

        public void SendEmail(MailMessage mailMessage)
        {
            MimeMessage emailMessage = CreateEmailMessage(_surveyQCStateManager.GetEmailConfiguration(), mailMessage);
            Send(_surveyQCStateManager.GetEmailConfiguration(), emailMessage); 
        }

        private MimeMessage CreateEmailMessage(EmailConfiguration emailConfiguration, MailMessage message)
        {
            MimeMessage emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(emailConfiguration.From, emailConfiguration.From));
            emailMessage.To.AddRange(message.To);
            emailMessage.Subject = message.Subject;
            emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = message.Content };
            return emailMessage;
        }

        private void Send(EmailConfiguration emailConfiguration, MimeMessage mailMessage)
        {
            using (var client = new SmtpClient())
            {
                try
                {
                    client.Connect(emailConfiguration.SmtpServer, emailConfiguration.Port, true);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    client.Authenticate(emailConfiguration.UserName, emailConfiguration.Password);
                    client.Send(mailMessage);
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    client.Disconnect(true);
                    client.Dispose();
                }
            }
        }
    }
}
