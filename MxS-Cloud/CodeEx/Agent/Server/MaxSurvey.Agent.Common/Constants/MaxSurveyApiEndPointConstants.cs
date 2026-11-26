using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Constants
{
    public class MaxSurveyApiEndPointConstants
    {
        public const string ResourceRoot = "/api/v3";
        //BackupServer

        public const string ServersRoot = "/Servers";
        public const string BackupServer = ServersRoot + "/{id}";
        public const string ServerRoot = "/Server";
    }
}
