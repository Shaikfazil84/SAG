using DocumentFormat.OpenXml.Drawing.Charts;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Chart;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Infrastructure.Charts.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.Charts
{
    public class MxSChartService : IMxSChartService
    {
        Dictionary<string, List<double>> seriesData;
        Dictionary<string, DefaultChartConfig> defaultChartConfig;
        public MxSChartService()
        {
            seriesData = new Dictionary<string, List<double>>();
        }
        public List<MxSChart> GetChartData(List<CorrectedSurvey> surveys)
        {
            List<DefaultChartConfig> ChartConfigs = EmbeddedResourceHelper.ReadResource<List<DefaultChartConfig>>("DefaultChartConfiguration.json");
            foreach (DefaultChartConfig ChartConfig in ChartConfigs)
            {
                defaultChartConfig.Add(ChartConfig.SeriesName, ChartConfig);
            }


            foreach (var survey in surveys)
            {
                CorrectedSurveyValues mfmValues = survey.Values.FirstOrDefault(a => a.CalculationType == Common.Enums.MxSCalculationType.MFM);
                CorrectedSurveyValues ifrValues = survey.Values.FirstOrDefault(a => a.CalculationType == Common.Enums.MxSCalculationType.IFR);
                CorrectedSurveyValues iifrValues = survey.Values.FirstOrDefault(a => a.CalculationType == Common.Enums.MxSCalculationType.IIFR);
                CorrectedSurveyValues cazValues = survey.Values.FirstOrDefault(a => a.CalculationType == Common.Enums.MxSCalculationType.Caz);
                CorrectedSurveyValues icaValues = survey.Values.FirstOrDefault(a => a.CalculationType == Common.Enums.MxSCalculationType.Ica);
                CorrectedSurveyValues rawValues = survey.Values.FirstOrDefault(a => a.CalculationType == Common.Enums.MxSCalculationType.Raw);

                //-----------------------------------------Azimuth------------------------------------------------------------------
                AddSeriesData("MMShortCollarAzimuth", mfmValues?.ShortCollarAzimuth ?? double.NaN);
                AddSeriesData("MMLongCollarAzimuth", mfmValues?.LongCollarAzimuth ?? double.NaN);
                AddSeriesData("IFRShortCollarAzimuth", ifrValues?.ShortCollarAzimuth ?? double.NaN);
                AddSeriesData("IFRLongCollarAzimuth", ifrValues?.LongCollarAzimuth ?? double.NaN);
                AddSeriesData("IIFRShortCollarAzimuth", iifrValues?.ShortCollarAzimuth ?? double.NaN);
                AddSeriesData("IIFRLongCollarAzimuth", iifrValues?.LongCollarAzimuth ?? double.NaN);
                AddSeriesData("MWDShortCollarAzimuth", survey.MWDShortCollar ?? double.NaN);
                AddSeriesData("MWDLongCollarAzimuth", survey.MWDLongCollar ?? double.NaN);
                //AddSeriesData("AzPumpStatus", (int)survey.PumpStatus);
                AddSeriesData("MWDIncAzimuth", survey.MWDInclination ?? double.NaN);
                AddSeriesData("GxyzIncAzimuth", survey.GxyzInclination ?? double.NaN);
                AddSeriesData("CazAzimuth", cazValues?.Azimuth ?? double.NaN);
                AddSeriesData("SolutionAzimuth", survey.SolAzm ?? double.NaN);
                AddSeriesData("AzRSSMin", survey.GetAzRSSMinValues().AzRSSMin);
                AddSeriesData("AzRSSMax", survey.GetAzRSSMaxValues().AzRSSMax);
                AddSeriesData("AziRSSLimit", survey.AzRssDynamicLimit ?? double.NaN);

                //-----------------------------------------BtDip--------------------------------------------------------------------
                //BtDip
                //AddSeriesData("BtDipPumpStatus", (int)survey.PumpStatus);
                AddSeriesData("MMBtDipLc", Math.Sqrt(Math.Pow((mfmValues.BTotal - (mfmValues.CorrectedSurvey.BtMeasured ?? 0)), 2) + Math.Pow(((mfmValues.Dip.Degree2Radian() - (mfmValues.CorrectedSurvey.DipMeasured ?? 0).Degree2Radian()) * (mfmValues.CorrectedSurvey.BtMeasured ?? 0)), 2)));
                AddSeriesData("MMBtDipSc", Math.Sqrt(Math.Pow((mfmValues.BTotal - mfmValues.BTotalBzCalc), 2) + Math.Pow(((mfmValues.Dip.Degree2Radian() - mfmValues.DipBzCalc.Degree2Radian()) * mfmValues.BTotalBzCalc), 2)));
                AddSeriesData("IFRBtDipSc", Math.Sqrt(Math.Pow((ifrValues?.BTotal ?? double.NaN) - (ifrValues?.BTotalBzCalc ?? double.NaN), 2) + Math.Pow((((ifrValues?.Dip ?? 0).Degree2Radian() - (ifrValues?.DipBzCalc ?? 0).Degree2Radian()) * (ifrValues?.BTotalBzCalc ?? double.NaN)), 2)));
                AddSeriesData("IFRBtDipLc", Math.Sqrt(Math.Pow((ifrValues?.BTotal ?? double.NaN) - (ifrValues?.CorrectedSurvey?.BtMeasured ?? double.NaN), 2) + Math.Pow((((ifrValues?.Dip ?? 0).Degree2Radian()) - ((ifrValues?.CorrectedSurvey?.DipMeasured ?? 0).Degree2Radian())) * (ifrValues?.CorrectedSurvey?.BtMeasured ?? double.NaN), 2)));
                AddSeriesData("IIFRBtDipSc", Math.Sqrt(Math.Pow((iifrValues?.BTotal ?? double.NaN) - (iifrValues?.BTotalBzCalc ?? double.NaN), 2) + Math.Pow((((iifrValues?.Dip ?? 0).Degree2Radian()) - (iifrValues?.DipBzCalc ?? 0).Degree2Radian()) * (iifrValues?.BTotalBzCalc ?? double.NaN), 2)));
                AddSeriesData("IIFRBtDipLc", Math.Sqrt(Math.Pow((iifrValues?.BTotal ?? double.NaN) - (iifrValues?.CorrectedSurvey?.BtMeasured ?? double.NaN), 2) + Math.Pow((((iifrValues?.Dip ?? 0).Degree2Radian() - (iifrValues?.CorrectedSurvey?.DipMeasured ?? 0).Degree2Radian()) * (iifrValues?.CorrectedSurvey?.BtMeasured ?? double.NaN)), 2)));
                //AddSeriesData("CazBtDipCalc", cazValues.BTotalDipBzCalc);
                AddSeriesData("CazBtDip", cazValues.BTotalDip);
                AddSeriesData("BtDipMMLc", mfmValues.LongCollarAzimuth);
                AddSeriesData("BtDipMMSc", mfmValues.ShortCollarAzimuth);
                AddSeriesData("BtDipGxyzInc", survey.GxyzInclination ?? double.NaN);
                AddSeriesData("BtDipSolution", survey.SolBtDip ?? double.NaN);
                AddSeriesData("BtDipNomMax", survey.GetNomBtDipQCMaxLimitValues().BtDipNomMax);
                //Additional
                AddSeriesData("MMBtDipQcSC", 425);
                AddSeriesData("MMBtDipQcLC", 650);
                AddSeriesData("IFRBtDipQcLC", 500);
                AddSeriesData("IFRBtDipQcSC", 300);
                AddSeriesData("IIFRBtDipQcLC", 500);
                AddSeriesData("IIFRBtDipQcSC", 300);

                //---------------------------------------------BTotal----------------------------------------------------------------
                AddSeriesData("MMBTotalNom", mfmValues.BTotal);
                AddSeriesData("MMBTotalBzC", mfmValues.BTotalBzCalc);
                AddSeriesData("BTotalMeasured", survey?.BtMeasured ?? double.NaN);
                AddSeriesData("IFRBTotalNom", ifrValues?.BTotal??double.NaN);
                AddSeriesData("IFRBTotalBzC", ifrValues?.BTotalBzCalc ?? double.NaN);
                AddSeriesData("IIFRBTotalNom", iifrValues?.BTotal ?? double.NaN );
                AddSeriesData("IIFRBTotalBzC", iifrValues?.BTotalBzCalc ?? double.NaN);
                AddSeriesData("CazBTotalCalc", cazValues.BTotalCalc);
                AddSeriesData("CazBTotal", cazValues.BTotal);
                AddSeriesData("BTotalGxyzInc", survey.GxyzInclination ?? double.NaN);
                AddSeriesData("BTotalMMSC", mfmValues.ShortCollarAzimuth);
                AddSeriesData("BTotalMMLC", mfmValues.LongCollarAzimuth);
                AddSeriesData("BTotalTemperature", survey.RawSurvey.Temperature == null ? double.NaN : survey.RawSurvey.Temperature.Value);
                AddSeriesData("BTotalNomBt", survey.NomBt ?? double.NaN);
                AddSeriesData("BTotalSolutionBt", survey.SolBt ?? double.NaN);
                AddSeriesData("BTotalNomBtQCMin", survey.GetNomBTotalQCLimitsValues().BTotalNomMin);
                AddSeriesData("BTotalNomBtQCMax", survey.GetNomBTotalQCLimitsValues().BTotalNomMax);
                AddSeriesData("MMBTotalQCMin", survey.GetMFMBTotalQCLimitsValues().BTotalMFMQCMin);
                AddSeriesData("MMBTotalQCMax", survey.GetMFMBTotalQCLimitsValues().BTotalMFMQCMax);
                AddSeriesData("IFRBTotalQCMin", survey.GetIFRBTotalQCLimitsValues().BTotalIFRQCMin);
                AddSeriesData("IFRBTotalQCMax", survey.GetIFRBTotalQCLimitsValues().BTotalIFRQCMax);
                AddSeriesData("IIFRBTotalQCMin", survey.GetIIFRBTotalQCLimitsValues().BTotalIIFRQCMin);
                AddSeriesData("IIFRBTotalQCMax", survey.GetIIFRBTotalQCLimitsValues().BTotalIIFRQCMax);

                //-------------------------------------------Declination-------------------------------------------------------------------

                AddSeriesData("DecMFM",mfmValues.Declination);
                AddSeriesData("DecIFR",ifrValues?.Declination ?? double.NaN);
                AddSeriesData("DecIIFR",iifrValues?.Declination?? double.NaN);
                AddSeriesData("DecNom",survey.NomDeclination ?? double.NaN);

                //-----------------------------------------------------Dip-----------------------------------------------------------------
               // AddSeriesData("Dip", survey.SolDip ?? double.NaN);
                //AddSeriesData("MMDipBzC", (int)survey.PumpStatus);
                AddSeriesData("MMDipNom",mfmValues.Dip);
                AddSeriesData("MMDipBzC", mfmValues.DipBzCalc);
                AddSeriesData("DipMeasured",survey.DipMeasured ?? double.NaN);
                AddSeriesData("IFRDipNom", ifrValues?.Dip ?? double.NaN);
                AddSeriesData("IFRDipBzC", ifrValues?.DipBzCalc ?? double.NaN);
                AddSeriesData("IIFRDipNom", iifrValues?.Dip ?? double.NaN);
                AddSeriesData("IIFRDipBzC", iifrValues?.DipBzCalc ??double.NaN);
                AddSeriesData("CazDipCalc", cazValues.DipCalc);
                AddSeriesData("CazDip", cazValues.Dip);
                AddSeriesData("DipGxyzInc",survey.GxyzInclination ?? double.NaN);
                AddSeriesData("DipMMSC", mfmValues.ShortCollarAzimuth);
                AddSeriesData("DipMMLC", mfmValues.LongCollarAzimuth);
                AddSeriesData("DipTemperature", survey.RawSurvey.Temperature == null ? double.NaN : survey.RawSurvey.Temperature.Value);
                AddSeriesData("DipNom", survey.NomDip ?? double.NaN);
                AddSeriesData("DipSolution",survey.SolDip ?? double.NaN);
                AddSeriesData("DipNomQCMin", survey.GetNomDipQCLimitValues().DipNomMin);
                AddSeriesData("DipNomQCMax", survey.GetNomDipQCLimitValues().DipNomMax);
                AddSeriesData("MMDipQCMin", survey.GetMFMDipQCLimitValues().DipMFMQCMin);
                AddSeriesData("MMDipQCMax", survey.GetMFMDipQCLimitValues().DipMFMQCMax);
                AddSeriesData("IFRDipQCMin", survey.GetIFRDipQCLimitValues().DipIIFRQCMin);
                AddSeriesData("IFRDipQCMax", survey.GetIFRDipQCLimitValues().DipIFRQCMax);
                AddSeriesData("IIFRDipQCMin", survey.GetIIFRDipQCLimitValues().DipIIFRQCMin);
                AddSeriesData("IIFRDipQCMax", survey.GetIIFRDipQCLimitValues().DipIIFRQCMax);



                //---------------------------------------Gt vs Hsg -------------------------------------------------------------------

                AddSeriesData("GtHsgGTotal", survey.SolGt ?? double.NaN);
                AddSeriesData("GtHsgIcarusGTotal", icaValues.CorrectedSurvey.Values != null && icaValues.CorrectedSurvey.Values.Any() ? icaValues.CorrectedSurvey.Values.First(v => !v.Deleted && v.CalculationType == MxSCalculationType.Ica).GTotal:double.NaN);
                AddSeriesData("GtHsgGTotalNom", survey.NomGt.Value);


            }


            Series xDepthSeries = new Series
            {
                name = "Measured Depth",
                data = surveys.Select(x => Math.Round(x.Depth, 2)).ToList(),
            };

            Series xHsgSeries = new Series
            {
                name = "Hsg",
                data = surveys.Select(x => Math.Round(x.HighSide.Limit360(), 2)).ToList(),
            };

            List<MxSChart> charts = new List<MxSChart>
            {
                new MxSChart
                {
                    Title = "Azimuth",
                    YAxisSeries = new List<Series>
                        {
                            CreateSeries("MFM SC"),
                            CreateSeries("MFM LC"),
                            CreateSeries("IFR SC"),
                            CreateSeries("IFR LC"),
                            CreateSeries("IIFR SC"),
                            CreateSeries("IIFR LC"),
                            CreateSeries("Caz"),
                            CreateSeries("MWD SC"),
                            CreateSeries("MWD LC"),
                           // CreateSeries("PumpStatus"),
                            CreateSeries("MwdInc"),
                            CreateSeries("GxyzInc"),

                            CreateSeries("SolutionAzimuth"),
                            CreateSeries("AzRSSMin"),
                            CreateSeries("AzRSSMax"),
                            CreateSeries("AziRSSLimit")
                        },
                    XAxisSeries = xDepthSeries
                },
                new MxSChart
                {
                     Title = "BtDip",
                    YAxisSeries = new List<Series>
                    {
                        //CreateSeries("BtDipPumpStatus"),
                     
                        CreateSeries("MMBtDipSc"),
                        CreateSeries("MMBtDipLc"),
                        CreateSeries("IFRBtDipSc"),
                        CreateSeries("IFRBtDipLc"),
                        CreateSeries("IIFRBtDipSc"),
                        CreateSeries("IIFRBtDipLc"),                   
                        //CreateSeries("CazBtDipCalc"),
                        CreateSeries("CazBtDip"),
                         CreateSeries("BtDipMMLc"),
                        CreateSeries("BtDipMMSc"),
                        CreateSeries("BtDipGxyzInc"),
                        CreateSeries("BtDipSolution"),
                        CreateSeries("BtDipNomMax")
                    },
                    XAxisSeries = xDepthSeries
                },
                new MxSChart
                {
                    Title="BTotal",
                    YAxisSeries = new List<Series>
                    {
                        //CreateSeries("MMBTotalNom"),
                        CreateSeries("MMBTotalBzC"),
                        CreateSeries("IFRBTotalBzC"),
                        CreateSeries("IIFRBTotalBzC"),
                        CreateSeries("BTotalMeasured"),
                        CreateSeries("CazBTotal"),
                        CreateSeries("CazBTotalCalc"),
                        CreateSeries("IFRBTotalNom"),
                        CreateSeries("IIFRBTotalNom"),
                        CreateSeries("BTotalGxyzInc"),
                        CreateSeries("MMSC"),
                        CreateSeries("MMLC"),
                        CreateSeries("Temperature"),
                        CreateSeries("BTotalNomBt"),
                        CreateSeries("BTotalSolutionBt"),
                        CreateSeries("BTotalNomBtQCMin"),
                        CreateSeries("BTotalNomBtQCMax"),
                        CreateSeries("MMBTotalQCMin"),
                        CreateSeries("MMBTotalQCMax"),
                        CreateSeries("IFRBTotalQCMin"),
                        CreateSeries("IFRBTotalQCMax"),
                        CreateSeries("IIFRBTotalQCMin"),
                        CreateSeries("IIFRBTotalQCMax"),

                    },
                    XAxisSeries= xDepthSeries
                },
                new MxSChart
                {
                    Title="Declination",
                    YAxisSeries = new List<Series>
                    {
                        CreateSeries("DecMFM"),
                        CreateSeries("DecIFR"),
                        CreateSeries("DecIIFR"),
                        CreateSeries("DecNom"),
                    },
                    XAxisSeries = xDepthSeries
                },
                new MxSChart
                {
                    Title="Dip",
                    YAxisSeries = new List<Series>
                    {
                        CreateSeries("MMDipBzC"),
                        CreateSeries("IIFRDipBzC"),
                        CreateSeries("IFRDipBzC"),
                        CreateSeries("DipMeasured"),
                        CreateSeries("CazDip"),
                        CreateSeries("MMDipNom"),
                        CreateSeries("IFRDipNom"),
                        CreateSeries("IIFRDipNom"),
                        CreateSeries("DipGxyzInc"),
                        CreateSeries("DipMMSC"),
                        CreateSeries("DipMMLC"),
                        CreateSeries("DipTemperature"),
                        CreateSeries("DipSolution"),
                        CreateSeries("DipNom"),
                        CreateSeries("DipNomQCMin"),
                        CreateSeries("DipNomQCMax"),
                        CreateSeries("MMDipQCMin"),
                        CreateSeries("MMDipQCMax"),
                        CreateSeries("IFRDipQCMin"),
                        CreateSeries("IFRDipQCMax"),
                        CreateSeries("IIFRDipQCMin"),
                        CreateSeries("IIFRDipQCMax"),
                    },
                    XAxisSeries = xDepthSeries
                },
                new MxSChart
                {
                    Title="Gt vs Hsg",
                    YAxisSeries = new List<Series>
                    {
                        CreateSeries("GtHsgGTotal"),
                        CreateSeries("GtHsgIcarusGTotal"),
                        CreateSeries("GtHsgGTotalNom"),

                    },
                    XAxisSeries = xHsgSeries
                }
            };

            return charts;
        }

        private void AddSeriesData(string seriesName, double value)
        {
            if (!seriesData.ContainsKey(seriesName))
                seriesData[seriesName] = new List<double>();
            seriesData[seriesName].Add(value);
        }
        private Series CreateSeries(string name)
        {
            defaultChartConfig.TryGetValue(name, out DefaultChartConfig chartConfig);
            return new Series(chartConfig)
            {
                data = seriesData.ContainsKey(name) ? seriesData[name] : new List<double>()
            };
            
            //return new Series
            //{
            //    name = name,
            //    data = seriesData.ContainsKey(name) ? seriesData[name] : new List<double>(),
            //    smooth = chartConfig.Smoothed,
            //};
        }
    }
}
