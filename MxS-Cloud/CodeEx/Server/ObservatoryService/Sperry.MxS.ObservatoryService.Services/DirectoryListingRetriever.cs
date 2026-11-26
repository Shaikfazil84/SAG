using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class DirectoryListingRetriever //: IDirectoryListingRetriever
    {
        public const string DefaultObservatoryExtension = ".dat";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="lastRunTime"></param>
        /// <param name="timeDifference"></param>
        /// <exception cref="System.FormatException">Throws when a parsed line of the data file contains an unexpected DateTime value</exception>
        /// <returns></returns>
        public async Task<List<string>> GetAvailableTargets(ExternalWebRequest target, DateTime lastRunTime, int timeDifference, ILogger<DataProcessor> maxSurveyLogger)
        {
            List<string> fileUrls = new List<string>();

            HtmlDocument doc = new HtmlDocument();
            //Rick; manual merge of changes done in 4.1 to incorporate into 4.2; looks like they just removed the parameter to sort by date (O=D).
            //target.Url = string.Format("{0}?C=M;O=D", target.Url);
            maxSurveyLogger.LogError($"Retrieve OBS Target List start - {DateTime.UtcNow}");
            target.Url = String.Format("{0}?C=M", target.Url);
            var result = await Sperry.MxS.Core.Common.Utilities.HTTPUtilities.GetWebpageSourceEx(target, maxSurveyLogger);
            maxSurveyLogger.LogError($"Retrieve OBS Target List end - {DateTime.UtcNow}");
            if (!string.IsNullOrWhiteSpace(result))
            {
                doc.LoadHtml(result);

                foreach (HtmlNode link in doc.DocumentNode.SelectNodes("//a[@href]"))
                {
                    HtmlAttribute att = link.Attributes["href"];
                    try
                    {
                        //here should check length, not good to throw exception
                        if (link.NextSibling.InnerText.TrimStart(' ').Length < 17)
                        {
                            continue;
                        }
                        string time = link.NextSibling.InnerText.TrimStart(' ').Substring(0, 17);
                        DateTime serverTime;
                        if (DateTime.TryParse(time, out serverTime))
                        {
                            serverTime = serverTime.AddHours(timeDifference);
                            if (serverTime.AddMinutes(1) >= lastRunTime)
                            {
                                var item = att.OwnerNode.InnerText;
                                if (item.EndsWith(DefaultObservatoryExtension, StringComparison.CurrentCultureIgnoreCase))
                                {
                                    fileUrls.Add(item);
                                }
                            }
                        }
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        //expected, do not throw
                    }
                    catch (FormatException ex) //datetime parsing exception
                    {
                        throw ex;
                    }
                    catch (NullReferenceException ex)
                    {
                        throw new FormatException("The target website returned an unexpected value", ex);
                    }
                    catch (Exception ex)
                    {
                        throw ex; // needs work
                    }
                }
            }
            return fileUrls;
        }
    }
}
