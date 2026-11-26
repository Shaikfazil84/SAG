using Sperry.Survey.QC.Common.Models.Mails;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface IEmailService
    {
        void SendEmail(MailMessage mailMessage);
    }
}
