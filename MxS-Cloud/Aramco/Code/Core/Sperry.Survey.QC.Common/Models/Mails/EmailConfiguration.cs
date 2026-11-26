using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models.Mails
{
    public class EmailConfiguration
    {
        public Guid Id { get; set; }  = Guid.NewGuid();

        public string From { get; set; }

        public string SmtpServer { get; set; }

        public int Port { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }
    }
}
