using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MaxSurvey.Agent.Common.Interfaces;

namespace MaxSurvey.Agent.Services
{
    public class LogService: ILogService
    {
        public LogService() 
        { }

        public async Task<List<string>> GetLatestLogMessages(string logDirectoryPath, int count)
        {
            var latestLogFile = Directory.GetFiles(logDirectoryPath, "AgentRollingDetail*.log")
                .OrderByDescending(f => new FileInfo(f).CreationTime)
                .FirstOrDefault();

            if (latestLogFile == null)
            {
                return new List<string>();
            }

            var completeMessages = new List<string>();

            try
            {
                using (var reader = new StreamReader(latestLogFile))
                {
                    string line;
                    var currentMessage = new List<string>();
                    var messageStarted = false;

                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        if (Regex.IsMatch(line, @"^-+$"))
                        {
                            if (messageStarted)
                            {
                                completeMessages.Add(string.Join(Environment.NewLine, currentMessage));
                                currentMessage.Clear();
                                messageStarted = false;
                            }
                            continue;
                        }

                        if (Regex.IsMatch(line, @"^\d{2}/\d{2}/\d{4} \d{2}:\d{2}:\d{2} (AM|PM)"))
                        {
                            if (messageStarted)
                            {
                                completeMessages.Add(string.Join(Environment.NewLine, currentMessage));
                            }

                            currentMessage = new List<string> { line };
                            messageStarted = true;
                        }
                        else if (messageStarted)
                        {
                            currentMessage.Add(line);
                        }
                    }

                    if (messageStarted)
                    {
                        completeMessages.Add(string.Join(Environment.NewLine, currentMessage));
                    }
                }

                return completeMessages.Count <= count
                    ? completeMessages
                    : completeMessages.Skip(Math.Max(0, completeMessages.Count - count)).ToList();
            }
            catch
            {
                return new List<string>();
            }
        }
    }
}
