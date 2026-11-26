using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.ObservatoryService.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.BGSWebsiteUtilities
{
    public class ObservatoryStationParser
    {
        public ObservatoryStation ParseRawObservatoryStationData(string dataFileContents, string observatoryName, string websiteName)
        {
            ObservatoryStation observatory = new ObservatoryStation();
            if (!string.IsNullOrEmpty(dataFileContents))
            {
                try
                {
                    StringReader strReader = new StringReader(dataFileContents);
                    if (observatoryName.LastIndexOf(".dat") == observatoryName.Length - 4)
                    {
                        observatoryName = observatoryName.Remove(observatoryName.Length - 13, 13);
                    }
                    observatory.Name = observatoryName;

                    bool bStart = false;
                    string aLine = null;
                    aLine = strReader.ReadLine();
                    if (aLine != null)
                    {
                        observatory.Description = aLine;
                    }
                    while (true)
                    {
                        aLine = strReader.ReadLine();
                        if (aLine != null)
                        {
                            if (aLine.Contains("Lat:") && aLine.Contains("Long:"))
                            {
                                observatory.Latitude = Double.Parse(aLine.Substring(aLine.IndexOf("Lat:") + 4, aLine.IndexOf("Long:") - aLine.IndexOf("Lat:") - 4).Trim());
                                observatory.Longitude = Double.Parse(aLine.Substring(aLine.IndexOf("Long:") + 5).Trim());
                            }
                            if (aLine.Contains("Date    UT       D       I      F"))
                            {
                                bStart = true;
                                aLine = strReader.ReadLine();
                            }
                            if (aLine.Contains("00/00/00"))
                            {
                                continue;
                            }
                            if (bStart)
                            {
                                try
                                {
                                    ObservatoryReading observatoryData = new ObservatoryReading();
                                    observatoryData.DateTime = aLine.Substring(0, 14).ConvertStringToDateTime("dd/MM/yy HH:mm");

                                    double declination = double.MinValue;
                                    double dip = double.MinValue;
                                    double btotal = double.MinValue;
                                    if (!double.TryParse(aLine.Substring(14, 8), out declination) ||
                                        !double.TryParse(aLine.Substring(22, 8), out dip) ||
                                        !double.TryParse(aLine.Substring(30, 8), out btotal))
                                    {
                                        continue;
                                    }

                                    observatoryData.BgsWebSiteName = websiteName;
                                    observatoryData.Declination = declination;
                                    observatoryData.Dip = dip;
                                    observatoryData.BTotal = btotal;

                                    observatoryData.ObservatoryStation = observatory;
                                    observatory.Data.Add(observatoryData);

                                    if (observatoryData.DateTime > observatory.LastUpdateTime)
                                    {
                                        observatory.LastUpdateTime = observatoryData.DateTime;
                                    }
                                }
                                catch (FormatException fex)
                                {
                                    // this means we had a bad parse of some bad data...someone should figure out what to do here, like logging, but business rules say to carry on.  -Hank 20160728
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                catch { }
            }
            return observatory;
        }
    }
}
