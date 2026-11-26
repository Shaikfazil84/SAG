using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.TempMgr.App.Interfaces.Services
{
    public interface ITemplateLogger
    {
        void ConfigureLogger(string logConfigurationFile);
        void Debug(string messageTemplate);

        void Debug(Exception exception, string messageTemplate);

        void Information(string messageTemplate);

        void Information(Exception exception, string messageTemplate);

        void Warning(string messageTemplate);

        void Warning(Exception exception, string messageTemplate);

        void Error(string messageTemplate);

        void Error(Exception exception, string messageTemplate);


        void Fatal(string messageTemplate);

        void Fatal(Exception exception, string messageTemplate);
    }
}
