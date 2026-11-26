import { Injectable, OnInit } from '@angular/core';
import * as _ from 'lodash';
import { MxSAppConstants } from '../models/MxSAppConstants';
import { MxSCalculationType } from '../enums/MxSCalculationType';
import { CorrectedSurveyValues } from '../models/CorrectedSurveyValues';
import { SeriesSelectionData } from '../models/Charts/SeriesSelectionData';
import { MxSState } from '../enums/MxSState';


@Injectable({
  providedIn: 'root'
})

export class ChartService implements OnInit {
  public allChartsData: any[] = new Array<any>();
  public rawsurvey: any;
  public runNumber: number;
  public serialNo: number;
  public pairs: { [key: string]: number[] } = {};
  public charts: MxSChart[] = [];
  public chartXSeriesDataObj: any = [];
  public newXseries: { [key: number]: (number | null) }[] = [];
  public chartXSeriesData: any = [];
  public XSeriesByChart: Map<string, NumberArray[]> = new Map<string, NumberArray[]>();
  public previousRun: number = 0;
  public solutionIdList: any = [];
  public seriesSelectionData: Array<SeriesSelectionData> = new Array<SeriesSelectionData>()
  public previousRunNumber: string = '';
  public tempSize: number = 0;
  public RunNullCountArrays: { [key: number]: (number | null) }[] = [];
  //public xseriesforparticularrun: { [key: number]: (number | null)[] } = {};
  public xseriesforparticularrun: { [chartName: string]: { [runKey: string]: (number | null)[] } } = {};




  public AzimuthSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.MMShortCollarAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.MMLongCollarAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.IFRShortCollarAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.IFRLongCollarAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.IIFRShortCollarAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.IIFRLongCollarAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.CazAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.MWDShortCollarAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.MWDLongCollarAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.MWDIncAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.GxyzIncAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.SolutionAzimuth, new Map<string, number[]>()],
    [MxSAppConstants.AzRSSMin, new Map<string, number[]>()],
    [MxSAppConstants.AzRSSMax, new Map<string, number[]>()],
    [MxSAppConstants.AziRSSLimit, new Map<string, number[]>()],
  ]);

  public BtDipSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.MMBtDipSC, new Map<string, number[]>()],
    [MxSAppConstants.MMBtDipLC, new Map<string, number[]>()],
    [MxSAppConstants.IFRBtDipSC, new Map<string, number[]>()],
    [MxSAppConstants.IFRBtDipLC, new Map<string, number[]>()],
    [MxSAppConstants.IIFRBtDipSC, new Map<string, number[]>()],
    [MxSAppConstants.IIFRBtDipLC, new Map<string, number[]>()],
    [MxSAppConstants.CazBtDipCalc, new Map<string, number[]>()],
    [MxSAppConstants.BtDipMMLC, new Map<string, number[]>()],
    [MxSAppConstants.BtDipMMSC, new Map<string, number[]>()],
    [MxSAppConstants.BtDipGxyzInc, new Map<string, number[]>()],
    [MxSAppConstants.BtDipSolution, new Map<string, number[]>()],
    [MxSAppConstants.BtDipNomMax, new Map<string, number[]>()],
    [MxSAppConstants.MMBtDipQcSC, new Map<string, number[]>()],
    [MxSAppConstants.MMBtDipQcLC, new Map<string, number[]>()],
    [MxSAppConstants.IFRBtDipQcLC, new Map<string, number[]>()],
    [MxSAppConstants.IFRBtDipQcSC, new Map<string, number[]>()],
    [MxSAppConstants.IIFRBtDipQcLC, new Map<string, number[]>()],
    [MxSAppConstants.IIFRBtDipQcSC, new Map<string, number[]>()],
  ]);

  public BTotalSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.MMBTotalBzC, new Map<string, number[]>()],
    [MxSAppConstants.IFRBTotalBzC, new Map<string, number[]>()],
    [MxSAppConstants.IIFRBTotalBzC, new Map<string, number[]>()],
    [MxSAppConstants.BTotalMeasured, new Map<string, number[]>()],
    [MxSAppConstants.CazBTotal, new Map<string, number[]>()],
    [MxSAppConstants.MMBTotalNom, new Map<string, number[]>()],
    [MxSAppConstants.IFRBTotalNom, new Map<string, number[]>()],
    [MxSAppConstants.IIFRBTotalNom, new Map<string, number[]>()],
    [MxSAppConstants.BTotalGxyzInc, new Map<string, number[]>()],
    [MxSAppConstants.BTotalMMSC, new Map<string, number[]>()],
    [MxSAppConstants.BTotalMMLC, new Map<string, number[]>()],
    [MxSAppConstants.BTotalTemperature, new Map<string, number[]>()],
    [MxSAppConstants.BTotalNomBt, new Map<string, number[]>()],
    [MxSAppConstants.BTotalSolutionBt, new Map<string, number[]>()],
    [MxSAppConstants.BTotalNomBtQCMin, new Map<string, number[]>()],
    [MxSAppConstants.BTotalNomBtQCMax, new Map<string, number[]>()],
    [MxSAppConstants.MMBTotalQCMin, new Map<string, number[]>()],
    [MxSAppConstants.MMBTotalQCMax, new Map<string, number[]>()],
    [MxSAppConstants.IFRBTotalQCMin, new Map<string, number[]>()],
    [MxSAppConstants.IFRBTotalQCMax, new Map<string, number[]>()],
    [MxSAppConstants.IIFRBTotalQCMin, new Map<string, number[]>()],
    [MxSAppConstants.MMBtDipSC, new Map<string, number[]>()],
  ]);

  public DeclinationSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.DecMFM, new Map<string, number[]>()],
    [MxSAppConstants.DecIFR, new Map<string, number[]>()],
    [MxSAppConstants.DecIIFR, new Map<string, number[]>()],
    [MxSAppConstants.DecNom, new Map<string, number[]>()]
  ]);
  public DipSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.MMDipBzC, new Map<string, number[]>()],
    [MxSAppConstants.IIFRDipBzC, new Map<string, number[]>()],
    [MxSAppConstants.IFRDipBzC, new Map<string, number[]>()],
    [MxSAppConstants.DipMeasured, new Map<string, number[]>()],
    [MxSAppConstants.CazDip, new Map<string, number[]>()],
    [MxSAppConstants.MMDipNom, new Map<string, number[]>()],
    [MxSAppConstants.IFRDipNom, new Map<string, number[]>()],
    [MxSAppConstants.IIFRDipNom, new Map<string, number[]>()],
    [MxSAppConstants.DipGxyzInc, new Map<string, number[]>()],
    [MxSAppConstants.DipMMSC, new Map<string, number[]>()],
    [MxSAppConstants.DipMMLC, new Map<string, number[]>()],
    [MxSAppConstants.DipTemperature, new Map<string, number[]>()],
    [MxSAppConstants.DipSolution, new Map<string, number[]>()],
    [MxSAppConstants.DipNom, new Map<string, number[]>()],
    [MxSAppConstants.DipNomQCMin, new Map<string, number[]>()],
    [MxSAppConstants.DipNomQCMax, new Map<string, number[]>()],
    [MxSAppConstants.MMDipQCMin, new Map<string, number[]>()],
    [MxSAppConstants.MMDipQCMax, new Map<string, number[]>()],
    [MxSAppConstants.IFRDipQCMin, new Map<string, number[]>()],
    [MxSAppConstants.IFRDipQCMax, new Map<string, number[]>()],
    [MxSAppConstants.IIFRDipQCMin, new Map<string, number[]>()],
    [MxSAppConstants.IIFRDipQCMax, new Map<string, number[]>()]
  ]);
  public GtvsHsgSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.GtHsgGTotal, new Map<string, number[]>()],
    [MxSAppConstants.GtHsgIcarusGTotal, new Map<string, number[]>()],
    [MxSAppConstants.GtHsgGTotalNom, new Map<string, number[]>()],
    [MxSAppConstants.GtHsgGTotalQCMin, new Map<string, number[]>()],
    [MxSAppConstants.GtHsgGTotalQCMax, new Map<string, number[]>()]
  ]);

  public BhAndBvSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.BvMeasured, new Map<string, number[]>()],
    [MxSAppConstants.BhMeasured, new Map<string, number[]>()],
    [MxSAppConstants.MFMBvBzCalc, new Map<string, number[]>()],
    [MxSAppConstants.MFMBhBzCalc, new Map<string, number[]>()],
    [MxSAppConstants.IFR1BvBzCalc, new Map<string, number[]>()],
    [MxSAppConstants.IFR1BhBzCalc, new Map<string, number[]>()],
    [MxSAppConstants.IFR2BvBzCalc, new Map<string, number[]>()],
    [MxSAppConstants.IFR2BhBzCalc, new Map<string, number[]>()],
    [MxSAppConstants.CazBh, new Map<string, number[]>()],
    [MxSAppConstants.CazBv, new Map<string, number[]>()],
    [MxSAppConstants.IFR1Bh, new Map<string, number[]>()],
    [MxSAppConstants.IFR1Bv, new Map<string, number[]>()],
    [MxSAppConstants.IFR2Bh, new Map<string, number[]>()],
    [MxSAppConstants.IFR2Bv, new Map<string, number[]>()],
    [MxSAppConstants.MFMBh, new Map<string, number[]>()],
    [MxSAppConstants.MFMBv, new Map<string, number[]>()],
    [MxSAppConstants.SolBv, new Map<string, number[]>()],
    [MxSAppConstants.SolBh, new Map<string, number[]>()],
    [MxSAppConstants.NomBv, new Map<string, number[]>()],
    [MxSAppConstants.NomBh, new Map<string, number[]>()],
  ]);
  public InclinationSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.MWDInclination, new Map<string, number[]>()],
    [MxSAppConstants.SagInclinationName, new Map<string, number[]>()],
    [MxSAppConstants.IcarusGxyzInclination, new Map<string, number[]>()],
    [MxSAppConstants.GxyzInclinationName, new Map<string, number[]>()],
    [MxSAppConstants.GxyInclination, new Map<string, number[]>()],
    [MxSAppConstants.GzInclination, new Map<string, number[]>()]
  ]);
  public GTOtalSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.GtGTotal, new Map<string, number[]>()],
    [MxSAppConstants.GtIcarusGTotal, new Map<string, number[]>()],
    [MxSAppConstants.GtGTotalNom, new Map<string, number[]>()],
    [MxSAppConstants.GtGTotalQCMax, new Map<string, number[]>()],
    [MxSAppConstants.GtGTotalQCMin, new Map<string, number[]>()]
  ]);
  public NEVUncertainitySeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.UncertaintySigmaN, new Map<string, number[]>()],
    [MxSAppConstants.UncertaintySigmaE, new Map<string, number[]>()],
    [MxSAppConstants.UncertaintySigmaV, new Map<string, number[]>()]
  ]);
  public HALUncertainitySeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.UncertaintySigmaH, new Map<string, number[]>()],
    [MxSAppConstants.UncertaintySigmaL, new Map<string, number[]>()],
    [MxSAppConstants.UncertaintySigmaA, new Map<string, number[]>()]
  ]);
  public HorizontalEllipseSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.UncertaintyHMajSA, new Map<string, number[]>()],
    [MxSAppConstants.UncertaintyHMinSA, new Map<string, number[]>()],
  ]);
  public EllipsoidSemiAxesSeriesData: Map<string, Map<string, number[]>> = new Map([
    [MxSAppConstants.UncertaintySemiAx1, new Map<string, number[]>()],
    [MxSAppConstants.UncertaintySemiAx2, new Map<string, number[]>()],
    [MxSAppConstants.UncertaintySemiAx3, new Map<string, number[]>()]
  ]);




  ngOnInit(): void {
    this.allChartsData = new Array<any>();
  }


  public GetAzimuthChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];

      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.MMShortCollarAzimuth,
          MxSAppConstants.MMLongCollarAzimuth,
          MxSAppConstants.IFRShortCollarAzimuth,
          MxSAppConstants.IFRLongCollarAzimuth,
          MxSAppConstants.IIFRShortCollarAzimuth,
          MxSAppConstants.IIFRLongCollarAzimuth,
          MxSAppConstants.CazAzimuth,
          MxSAppConstants.MWDShortCollarAzimuth,
          MxSAppConstants.MWDLongCollarAzimuth,
          MxSAppConstants.MWDIncAzimuth,
          MxSAppConstants.GxyzIncAzimuth,
          MxSAppConstants.SolutionAzimuth,
          MxSAppConstants.AzRSSMin,
          MxSAppConstants.AzRSSMax,
          MxSAppConstants.AziRSSLimit,
          MxSAppConstants.PumpStatusName

        ];
      } else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.MMShortCollarAzimuth:
            constantsToLoad.push(MxSAppConstants.MMShortCollarAzimuth);
            break;
          case MxSAppConstants.MMLongCollarAzimuth:
            constantsToLoad.push(MxSAppConstants.MMLongCollarAzimuth);
            break;
          case MxSAppConstants.IFRShortCollarAzimuth:
            constantsToLoad.push(MxSAppConstants.IFRShortCollarAzimuth);
            break;
          case MxSAppConstants.IFRLongCollarAzimuth:
            constantsToLoad.push(MxSAppConstants.IFRLongCollarAzimuth);
            break;
          case MxSAppConstants.IIFRShortCollarAzimuth:
            constantsToLoad.push(MxSAppConstants.IIFRShortCollarAzimuth);
            break;
          case MxSAppConstants.IIFRLongCollarAzimuth:
            constantsToLoad.push(MxSAppConstants.IIFRLongCollarAzimuth);
            break;
          case MxSAppConstants.CazAzimuth:
            constantsToLoad.push(MxSAppConstants.CazAzimuth);
            break;
          case MxSAppConstants.MWDShortCollarAzimuth:
            constantsToLoad.push(MxSAppConstants.MWDShortCollarAzimuth);
            break;
          case MxSAppConstants.MWDLongCollarAzimuth:
            constantsToLoad.push(MxSAppConstants.MWDLongCollarAzimuth);
            break;
          case MxSAppConstants.MWDIncAzimuth:
            constantsToLoad.push(MxSAppConstants.MWDIncAzimuth);
            break;
          case MxSAppConstants.GxyzIncAzimuth:
            constantsToLoad.push(MxSAppConstants.GxyzIncAzimuth);
            break;
          case MxSAppConstants.SolutionAzimuth:
            constantsToLoad.push(MxSAppConstants.SolutionAzimuth);
            break;
          case MxSAppConstants.AzRSSMin:
            constantsToLoad.push(MxSAppConstants.AzRSSMin);
            break;
          case MxSAppConstants.AzRSSMax:
            constantsToLoad.push(MxSAppConstants.AzRSSMax);
            break;
          case MxSAppConstants.AziRSSLimit:
            constantsToLoad.push(MxSAppConstants.AziRSSLimit);
            break;
          case MxSAppConstants.PumpStatusName:
            constantsToLoad.push(MxSAppConstants.PumpStatusName);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }

      // Loop through the constants and load the data
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;

        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.MMShortCollarAzimuth:
            value = mfmValues?.ShortCollarAzimuth ?? NaN;
            break;
          case MxSAppConstants.MMLongCollarAzimuth:
            value = mfmValues?.LongCollarAzimuth ?? NaN;
            break;
          case MxSAppConstants.IFRShortCollarAzimuth:
            value = ifrValues?.ShortCollarAzimuth ?? NaN;
            break;
          case MxSAppConstants.IFRLongCollarAzimuth:
            value = ifrValues?.LongCollarAzimuth ?? NaN;
            break;
          case MxSAppConstants.IIFRShortCollarAzimuth:
            value = iifrValues?.ShortCollarAzimuth ?? NaN;
            break;
          case MxSAppConstants.IIFRLongCollarAzimuth:
            value = iifrValues?.LongCollarAzimuth ?? NaN;
            break;
          case MxSAppConstants.MWDShortCollarAzimuth:
            value = survey.MWDShortCollar ?? NaN;
            break;
          case MxSAppConstants.MWDLongCollarAzimuth:
            value = survey.MWDLongCollar ?? NaN;
            break;
          case MxSAppConstants.MWDIncAzimuth:
            value = survey.MWDInclination ?? NaN;
            break;
          case MxSAppConstants.GxyzIncAzimuth:
            value = survey.GxyzInclination ?? NaN;
            break;
          case MxSAppConstants.CazAzimuth:
            value = cazValues?.Azimuth ?? NaN;
            break;
          case MxSAppConstants.SolutionAzimuth:
            value = survey.SolAzm ?? NaN;
            break;
          case MxSAppConstants.AzRSSMin:
            value = this.getAzRSSMinValues(survey).AzRSSMin;
            break;
          case MxSAppConstants.AzRSSMax:
            value = this.getAzRSSMaxValues(survey).AzRSSMax;
            break;
          case MxSAppConstants.AziRSSLimit:
            value = survey.AzRssDynamicLimit ?? NaN;
            break;
          case MxSAppConstants.PumpStatusName:
            value = survey.PumpStatus as number
            break;
          // Add other cases as needed
          default:
            // Handle default case if necessary
            break;
        }
        this.addSeriesData(this.AzimuthSeriesData, constant, key, value);

      });

    })
      ;
    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };



    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    ;
    const selectedChart = 0;
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.Azimuth);

  }
  public GetBtDipChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.MMBtDipSC,
          MxSAppConstants.MMBtDipLC,
          MxSAppConstants.IFRBtDipSC,
          MxSAppConstants.IFRBtDipLC,
          MxSAppConstants.IIFRBtDipSC,
          MxSAppConstants.IIFRBtDipLC,
          MxSAppConstants.CazBtDipCalc,
          MxSAppConstants.BtDipMMLC,
          MxSAppConstants.BtDipMMSC,
          MxSAppConstants.BtDipGxyzInc,
          MxSAppConstants.BtDipSolution,
          MxSAppConstants.BtDipNomMax,
          MxSAppConstants.MMBtDipQcSC,
          MxSAppConstants.MMBtDipQcLC,
          MxSAppConstants.IFRBtDipQcLC,
          MxSAppConstants.IFRBtDipQcSC,
          MxSAppConstants.IIFRBtDipQcLC,
          MxSAppConstants.IIFRBtDipQcSC,
          MxSAppConstants.PumpStatusName
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.MMBtDipSC:
            constantsToLoad.push(MxSAppConstants.MMBtDipSC);
            break;
          case MxSAppConstants.MMBtDipLC:
            constantsToLoad.push(MxSAppConstants.MMBtDipLC);
            break;
          case MxSAppConstants.IFRBtDipSC:
            constantsToLoad.push(MxSAppConstants.IFRBtDipSC);
            break;
          case MxSAppConstants.IFRBtDipLC:
            constantsToLoad.push(MxSAppConstants.IFRBtDipLC);
            break;
          case MxSAppConstants.IIFRBtDipSC:
            constantsToLoad.push(MxSAppConstants.IIFRBtDipSC);
            break;
          case MxSAppConstants.IIFRBtDipLC:
            constantsToLoad.push(MxSAppConstants.IIFRBtDipLC);
            break;
          case MxSAppConstants.CazBtDipCalc:
            constantsToLoad.push(MxSAppConstants.CazBtDipCalc);
            break;
          case MxSAppConstants.BtDipMMLC:
            constantsToLoad.push(MxSAppConstants.BtDipMMLC);
            break;
          case MxSAppConstants.BtDipMMSC:
            constantsToLoad.push(MxSAppConstants.BtDipMMSC);
            break;
          case MxSAppConstants.BtDipGxyzInc:
            constantsToLoad.push(MxSAppConstants.BtDipGxyzInc);
            break;
          case MxSAppConstants.BtDipSolution:
            constantsToLoad.push(MxSAppConstants.BtDipSolution);
            break;
          case MxSAppConstants.BtDipNomMax:
            constantsToLoad.push(MxSAppConstants.BtDipNomMax);
            break;
          case MxSAppConstants.MMBtDipQcSC:
            constantsToLoad.push(MxSAppConstants.MMBtDipQcSC);
            break;
          case MxSAppConstants.MMBtDipQcLC:
            constantsToLoad.push(MxSAppConstants.MMBtDipQcLC);
            break;
          case MxSAppConstants.IFRBtDipQcSC:
            constantsToLoad.push(MxSAppConstants.IFRBtDipQcSC);
            break;
          case MxSAppConstants.IIFRBtDipQcLC:
            constantsToLoad.push(MxSAppConstants.IIFRBtDipQcLC);
            break;
          case MxSAppConstants.IIFRBtDipQcSC:
            constantsToLoad.push(MxSAppConstants.IIFRBtDipQcSC);
            break;
          case MxSAppConstants.PumpStatusName:
            constantsToLoad.push(MxSAppConstants.PumpStatusName);
            break;
          // Add other cases as needed
          default:
            // Handle default case if necessary
            break;
        }
      }
      // Loop through the constants and load the data
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;

        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.MMBtDipLC:
            value = Math.sqrt(
              Math.pow((mfmValues?.BTotal - (survey?.BtMeasured ?? 0)), 2) +
              Math.pow(((this.degree2Radian(mfmValues?.Dip) - this.degree2Radian(survey?.DipMeasured ?? 0)) * (survey?.BtMeasured ?? 0)), 2)
            );;
            break;
          case MxSAppConstants.MMBtDipSC:
            value = Math.sqrt(
              Math.pow((mfmValues?.BTotal - mfmValues?.BTotalBzCalc), 2) +
              Math.pow(((this.degree2Radian(mfmValues?.Dip) - this.degree2Radian(mfmValues?.DipBzCalc)) * mfmValues?.BTotalBzCalc), 2)
            );
            break;
          case MxSAppConstants.IFRBtDipSC:
            value = Math.sqrt(
              Math.pow((ifrValues?.BTotal ?? NaN) - (ifrValues?.BTotalBzCalc ?? NaN), 2) +
              Math.pow(((this.degree2Radian(ifrValues?.Dip ?? 0) - this.degree2Radian(ifrValues?.DipBzCalc ?? 0)) * (ifrValues?.BTotalBzCalc ?? NaN)), 2)
            );
            break;
          case MxSAppConstants.IFRBtDipLC:
            value = Math.sqrt(
              Math.pow((ifrValues?.BTotal ?? NaN) - (survey?.BtMeasured ?? NaN), 2) +
              Math.pow(((this.degree2Radian(ifrValues?.Dip ?? 0) - this.degree2Radian(survey?.DipMeasured ?? 0)) * (survey?.BtMeasured ?? NaN)), 2)
            );
            break;
          case MxSAppConstants.IIFRBtDipSC:
            value = Math.sqrt(
              Math.pow((iifrValues?.BTotal ?? NaN) - (iifrValues?.BTotalBzCalc ?? NaN), 2) +
              Math.pow(((this.degree2Radian(iifrValues?.Dip ?? 0) - this.degree2Radian(iifrValues?.DipBzCalc ?? 0)) * (iifrValues?.BTotalBzCalc ?? NaN)), 2)
            );
            break;
          case MxSAppConstants.IIFRBtDipLC:
            value = Math.sqrt(
              Math.pow((iifrValues?.BTotal ?? NaN) - (survey?.BtMeasured ?? NaN), 2) +
              Math.pow(((this.degree2Radian(iifrValues?.Dip ?? 0) - this.degree2Radian(survey?.DipMeasured ?? 0)) * (survey?.BtMeasured ?? NaN)), 2)
            );
            break;
          case MxSAppConstants.CazBtDipCalc:
            value = cazValues?.BTotalDip ?? NaN;
            break;
          case MxSAppConstants.BtDipMMLC:
            value = mfmValues?.LongCollarAzimuth;
            break;
          case MxSAppConstants.BtDipMMSC:
            value = mfmValues?.ShortCollarAzimuth;
            break;
          case MxSAppConstants.BtDipGxyzInc:
            value = survey.GxyzInclination ?? NaN;
            break;
          case MxSAppConstants.BtDipSolution:
            value = survey.SolBtDip ?? NaN;
            break;
          case MxSAppConstants.BtDipNomMax:
            value = this.getNomBtDipQCMaxLimitValues(survey).BtDipNomMax;
            break;
          case MxSAppConstants.MMBtDipQcSC:
            value = 425;
            break;
          case MxSAppConstants.MMBtDipQcLC:
            value = 650;
            break;
          case MxSAppConstants.IFRBtDipQcLC:
            value = 500;
            break;
          case MxSAppConstants.IFRBtDipQcSC:
            value = 300;
            break;
          case MxSAppConstants.IIFRBtDipQcLC:
            value = 500;
            break;
          case MxSAppConstants.IIFRBtDipQcSC:
            value = 300
            break;
          case MxSAppConstants.PumpStatusName:
            value = survey.PumpStatus as number
            break;
          // Add other cases as needed
          default:
            // Handle default case if necessary
            break;
        }

        //  this.addBtDipSeriesData(constant, key, value);
        this.addSeriesData(this.BtDipSeriesData, constant, key, value);

      });

    })
    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };


    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.BtDip);

  }
  public GetBTotalChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.MMBTotalBzC,
          MxSAppConstants.IFRBTotalBzC,
          MxSAppConstants.IIFRBTotalBzC,
          MxSAppConstants.BTotalMeasured,
          MxSAppConstants.CazBTotal,
          MxSAppConstants.MMBTotalNom,
          MxSAppConstants.IFRBTotalNom,
          MxSAppConstants.IIFRBTotalNom,
          MxSAppConstants.BTotalGxyzInc,
          MxSAppConstants.BTotalMMSC,
          MxSAppConstants.BTotalMMLC,
          MxSAppConstants.BTotalTemperature,
          MxSAppConstants.BTotalNomBt,
          MxSAppConstants.BTotalSolutionBt,
          MxSAppConstants.BTotalNomBtQCMin,
          MxSAppConstants.BTotalNomBtQCMax,
          MxSAppConstants.MMBTotalQCMin,
          MxSAppConstants.PumpStatusName,
          MxSAppConstants.MMBTotalQCMax,
          MxSAppConstants.IFRBTotalQCMin,
          MxSAppConstants.IFRBTotalQCMax,
          MxSAppConstants.IIFRBTotalQCMin,
          MxSAppConstants.IIFRBTotalQCMax
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.MMBTotalBzC:
            constantsToLoad.push(MxSAppConstants.MMBTotalBzC);
            break;
          case MxSAppConstants.IFRBTotalBzC:
            constantsToLoad.push(MxSAppConstants.IFRBTotalBzC);
            break;
          case MxSAppConstants.IIFRBTotalBzC:
            constantsToLoad.push(MxSAppConstants.IIFRBTotalBzC);
            break;
          case MxSAppConstants.BTotalMeasured:
            constantsToLoad.push(MxSAppConstants.BTotalMeasured);
            break;
          case MxSAppConstants.CazBTotal:
            constantsToLoad.push(MxSAppConstants.CazBTotal);
            break;
          case MxSAppConstants.MMBTotalNom:
            constantsToLoad.push(MxSAppConstants.MMBTotalNom);
            break;
          case MxSAppConstants.IFRBTotalNom:
            constantsToLoad.push(MxSAppConstants.IFRBTotalNom);
            break;
          case MxSAppConstants.IIFRBTotalNom:
            constantsToLoad.push(MxSAppConstants.IIFRBTotalNom);
            break;
          case MxSAppConstants.BTotalGxyzInc:
            constantsToLoad.push(MxSAppConstants.BTotalGxyzInc);
            break;
          case MxSAppConstants.BTotalMMSC:
            constantsToLoad.push(MxSAppConstants.BTotalMMSC);
            break;
          case MxSAppConstants.BTotalMMLC:
            constantsToLoad.push(MxSAppConstants.BTotalMMLC);
            break;
          case MxSAppConstants.BTotalTemperature:
            constantsToLoad.push(MxSAppConstants.BTotalTemperature);
            break;
          case MxSAppConstants.BTotalNomBt:
            constantsToLoad.push(MxSAppConstants.BTotalNomBt);
            break;
          case MxSAppConstants.BTotalSolutionBt:
            constantsToLoad.push(MxSAppConstants.BTotalSolutionBt);
            break;
          case MxSAppConstants.BTotalNomBtQCMin:
            constantsToLoad.push(MxSAppConstants.BTotalNomBtQCMin);
            break;
          case MxSAppConstants.BTotalNomBtQCMax:
            constantsToLoad.push(MxSAppConstants.BTotalNomBtQCMax);
            break;
          case MxSAppConstants.MMBTotalQCMin:
            constantsToLoad.push(MxSAppConstants.MMBTotalQCMin);
            break;
          case MxSAppConstants.MMBTotalQCMax:
            constantsToLoad.push(MxSAppConstants.MMBTotalQCMax);
            break;
          case MxSAppConstants.IFRBTotalQCMin:
            constantsToLoad.push(MxSAppConstants.IFRBTotalQCMin);
            break;
          case MxSAppConstants.IFRBTotalQCMax:
            constantsToLoad.push(MxSAppConstants.IFRBTotalQCMax);
            break;
          case MxSAppConstants.IIFRBTotalQCMin:
            constantsToLoad.push(MxSAppConstants.IIFRBTotalQCMin);
            break;
          case MxSAppConstants.IIFRBTotalQCMax:
            constantsToLoad.push(MxSAppConstants.IIFRBTotalQCMax);
            break;
          case MxSAppConstants.PumpStatusName:
            constantsToLoad.push(MxSAppConstants.PumpStatusName);
            break;

          // Add other cases as needed
          default:
            // Handle default case if necessary
            break;
        }
      }
      // Loop through the constants and load the data
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;

        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.MMBTotalBzC:
            value = mfmValues?.BTotalBzCalc;
            break;
          case MxSAppConstants.IFRBTotalBzC:
            value = ifrValues?.BTotalBzCalc ?? NaN;
            break;
          case MxSAppConstants.IIFRBTotalBzC:
            value = iifrValues?.BTotalBzCalc ?? NaN;
            break;
          case MxSAppConstants.BTotalMeasured:
            value = survey?.BtMeasured ?? NaN;
            break;
          case MxSAppConstants.CazBTotal:
            value = cazValues?.BTotal ?? NaN;
            break;
          case MxSAppConstants.MMBTotalNom:
            value = mfmValues?.BTotal;
            break;
          case MxSAppConstants.IFRBTotalNom:
            value = ifrValues?.BTotal ?? NaN;
            break;
          case MxSAppConstants.IIFRBTotalNom:
            value = iifrValues?.BTotal ?? NaN;
            break;
          case MxSAppConstants.BTotalGxyzInc:
            value = survey.GxyzInclination ?? NaN;
            break;
          case MxSAppConstants.BTotalMMSC:
            value = mfmValues?.ShortCollarAzimuth;
            break;
          case MxSAppConstants.BTotalMMLC:
            value = mfmValues?.LongCollarAzimuth;
            break;
          case MxSAppConstants.BTotalTemperature:
            value = survey.RawSurvey.Temperature == null ? NaN : survey.RawSurvey.Temperature;
            break;
          case MxSAppConstants.BTotalNomBt:
            value = survey.NomBt ?? NaN;
            break;
          case MxSAppConstants.BTotalSolutionBt:
            value = survey.SolBt ?? NaN;
            break;
          case MxSAppConstants.BTotalNomBtQCMin:
            value = this.getNomBTotalQCLimitsValues(survey).BTotalNomMin;
            break;
          case MxSAppConstants.BTotalNomBtQCMax:
            value = this.getNomBTotalQCLimitsValues(survey).BTotalNomMax;
            break;
          case MxSAppConstants.MMBTotalQCMin:
            value = this.getMFMBTotalQCLimitsValues(survey).BTotalMFMQCMin
            break;
          case MxSAppConstants.MMBTotalQCMax:
            value = this.getMFMBTotalQCLimitsValues(survey).BTotalMFMQCMax
            break;
          case MxSAppConstants.IFRBTotalQCMin:
            value = this.getIFRBTotalQCLimitsValues(survey).BTotalIFRQCMin
            break;
          case MxSAppConstants.IFRBTotalQCMax:
            value = this.getIFRBTotalQCLimitsValues(survey).BTotalIFRQCMax
            break;
          case MxSAppConstants.IIFRBTotalQCMin:
            value = this.getIIFRBTotalQCLimitsValues(survey).BTotalIIFRQCMin
            break;
          case MxSAppConstants.IIFRBTotalQCMax:
            value = this.getIIFRBTotalQCLimitsValues(survey).BTotalIIFRQCMax
            break;
          case MxSAppConstants.PumpStatusName:
            value = survey.PumpStatus as number
            break;
          // Add other cases as needed
          default:
            // Handle default case if necessary
            break;
        }

        this.addSeriesData(this.BTotalSeriesData, constant, key, value);

      });
    })
    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };

    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.BTotal);

  }
  public GetDeclinationChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.DecMFM,
          MxSAppConstants.DecIFR,
          MxSAppConstants.DecIIFR,
          MxSAppConstants.DecNom,
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.DecMFM:
            constantsToLoad.push(MxSAppConstants.DecMFM);
            break;
          case MxSAppConstants.DecIFR:
            constantsToLoad.push(MxSAppConstants.DecIFR);
            break;
          case MxSAppConstants.DecIIFR:
            constantsToLoad.push(MxSAppConstants.DecIIFR);
            break;
          case MxSAppConstants.DecNom:
            constantsToLoad.push(MxSAppConstants.DecNom);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;

        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.DecMFM:
            value = mfmValues?.Declination ?? NaN;
            break;
          case MxSAppConstants.DecIFR:
            value = ifrValues?.Declination ?? NaN;
            break;
          case MxSAppConstants.DecIIFR:
            value = iifrValues?.Declination ?? NaN;
            break;
          case MxSAppConstants.DecNom:
            value = survey.NomDeclination ?? NaN;
            break;
        }
        this.addSeriesData(this.DeclinationSeriesData, constant, key, value);
      })
    })
    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };


    if (this.runNumber == this.previousRun) {
      this.previousRun = this.runNumber;
    }
    //else {
    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.Declination);
  }
  public GetDipChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.MMDipBzC,
          MxSAppConstants.IIFRDipBzC,
          MxSAppConstants.IFRDipBzC,
          MxSAppConstants.DipMeasured,
          MxSAppConstants.CazDip,
          MxSAppConstants.MMDipNom,
          MxSAppConstants.IFRDipNom,
          MxSAppConstants.IIFRDipNom,
          MxSAppConstants.DipGxyzInc,
          MxSAppConstants.DipMMSC,
          MxSAppConstants.DipMMLC,
          MxSAppConstants.DipTemperature,
          MxSAppConstants.DipSolution,
          MxSAppConstants.DipNom,
          MxSAppConstants.DipNomQCMin,
          MxSAppConstants.DipNomQCMax,
          MxSAppConstants.MMDipQCMin,
          MxSAppConstants.MMDipQCMax,
          MxSAppConstants.IFRDipQCMin,
          MxSAppConstants.IFRDipQCMax,
          MxSAppConstants.IIFRDipQCMin,
          MxSAppConstants.IIFRDipQCMax,
          MxSAppConstants.PumpStatusName
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.MMDipBzC:
            constantsToLoad.push(MxSAppConstants.MMDipBzC);
            break;
          case MxSAppConstants.IIFRDipBzC:
            constantsToLoad.push(MxSAppConstants.IIFRDipBzC);
            break;
          case MxSAppConstants.IFRDipBzC:
            constantsToLoad.push(MxSAppConstants.IFRDipBzC);
            break;
          case MxSAppConstants.DipMeasured:
            constantsToLoad.push(MxSAppConstants.DipMeasured);
            break;
          case MxSAppConstants.CazDip:
            constantsToLoad.push(MxSAppConstants.CazDip);
            break;
          case MxSAppConstants.MMDipNom:
            constantsToLoad.push(MxSAppConstants.MMDipNom);
            break;
          case MxSAppConstants.IFRDipNom:
            constantsToLoad.push(MxSAppConstants.IFRDipNom);
            break;
          case MxSAppConstants.IIFRDipNom:
            constantsToLoad.push(MxSAppConstants.IIFRDipNom);
            break;
          case MxSAppConstants.DipGxyzInc:
            constantsToLoad.push(MxSAppConstants.DipGxyzInc);
            break;
          case MxSAppConstants.DipMMSC:
            constantsToLoad.push(MxSAppConstants.DipMMSC);
            break;
          case MxSAppConstants.DipMMLC:
            constantsToLoad.push(MxSAppConstants.DipMMLC);
            break;
          case MxSAppConstants.DipTemperature:
            constantsToLoad.push(MxSAppConstants.DipTemperature);
            break;
          case MxSAppConstants.DipSolution:
            constantsToLoad.push(MxSAppConstants.DipSolution);
            break;
          case MxSAppConstants.DipNom:
            constantsToLoad.push(MxSAppConstants.DipNom);
            break;
          case MxSAppConstants.DipNomQCMin:
            constantsToLoad.push(MxSAppConstants.DipNomQCMin);
            break;
          case MxSAppConstants.DipNomQCMax:
            constantsToLoad.push(MxSAppConstants.DipNomQCMax);
            break;
          case MxSAppConstants.MMDipQCMin:
            constantsToLoad.push(MxSAppConstants.MMDipQCMin);
            break;
          case MxSAppConstants.MMDipQCMax:
            constantsToLoad.push(MxSAppConstants.MMDipQCMax);
            break;
          case MxSAppConstants.IFRDipQCMin:
            constantsToLoad.push(MxSAppConstants.IFRDipQCMin);
            break;
          case MxSAppConstants.IIFRDipQCMin:
            constantsToLoad.push(MxSAppConstants.IFRDipQCMax);
            break;
          case MxSAppConstants.IIFRDipQCMin:
            constantsToLoad.push(MxSAppConstants.IIFRDipQCMin);
            break;
          case MxSAppConstants.IIFRDipQCMax:
            constantsToLoad.push(MxSAppConstants.IIFRDipQCMax);
            break;
          case MxSAppConstants.PumpStatusName:
            constantsToLoad.push(MxSAppConstants.PumpStatusName);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;

        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.MMDipBzC:
            value = mfmValues?.DipBzCalc ?? NaN;
            break;
          case MxSAppConstants.IIFRDipBzC:
            value = iifrValues?.DipBzCalc ?? NaN;
            break;
          case MxSAppConstants.IFRDipBzC:
            value = ifrValues?.DipBzCalc ?? NaN;
            break;
          case MxSAppConstants.DipMeasured:
            value = survey.DipMeasured ?? NaN;
            break;
          case MxSAppConstants.CazDip:
            value = cazValues?.Dip ?? NaN;
            break;
          case MxSAppConstants.MMDipNom:
            value = mfmValues?.Dip;
            break;
          case MxSAppConstants.IFRDipNom:
            value = ifrValues?.Dip ?? NaN;
            break;
          case MxSAppConstants.IIFRDipNom:
            value = iifrValues?.Dip ?? NaN;
            break;
          case MxSAppConstants.DipGxyzInc:
            value = survey.GxyzInclination ?? NaN;
            break;
          case MxSAppConstants.DipMMSC:
            value = mfmValues?.ShortCollarAzimuth
            break;
          case MxSAppConstants.DipMMLC:
            value = mfmValues?.LongCollarAzimuth;
            break;
          case MxSAppConstants.DipTemperature:
            value = survey.RawSurvey.Temperature == null ? NaN : survey.RawSurvey.Temperature;;
            break;
          case MxSAppConstants.DipSolution:
            value = survey.SolDip ?? NaN;
            break;
          case MxSAppConstants.DipNom:
            value = survey.NomDip ?? NaN;
            break;
          case MxSAppConstants.DipNomQCMin:
            value = this.getNomDipQCLimitValues(survey).DipNomMin;
            break;
          case MxSAppConstants.DipNomQCMax:
            value = this.getNomDipQCLimitValues(survey).DipNomMax;
            break;
          case MxSAppConstants.MMDipQCMin:
            value = this.getMFMDipQCLimitValues(survey).DipMFMQCMin;
            break;
          case MxSAppConstants.MMDipQCMax:
            value = this.getMFMDipQCLimitValues(survey).DipMFMQCMax;
            break;
          case MxSAppConstants.IFRDipQCMin:
            value = this.getIFRDipQCLimitValues(survey).DipIFRQCMin;
            break;
          case MxSAppConstants.IFRDipQCMax:
            value = this.getIFRDipQCLimitValues(survey).DipIFRQCMax;
            break;
          case MxSAppConstants.IIFRDipQCMin:
            value = this.getIIFRDipQCLimitValues(survey).DipIIFRQCMin;
            break;
          case MxSAppConstants.IIFRDipQCMax:
            value = this.getIIFRDipQCLimitValues(survey).DipIIFRQCMax;
            break;
          case MxSAppConstants.PumpStatusName:
            value = survey.PumpStatus as number
            break;
        }
        this.addSeriesData(this.DipSeriesData, constant, key, value);
      })
    })
    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };


    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.Dip);
  }
  public GetGtvsHsgChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, well: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.GtHsgGTotal,
          MxSAppConstants.GtHsgIcarusGTotal,
          MxSAppConstants.GtHsgGTotalNom,
          MxSAppConstants.GtHsgGTotalQCMin,
          MxSAppConstants.GtHsgGTotalQCMax
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.GtHsgGTotal:
            constantsToLoad.push(MxSAppConstants.GtHsgGTotal);
            break;
          case MxSAppConstants.GtHsgIcarusGTotal:
            constantsToLoad.push(MxSAppConstants.GtHsgIcarusGTotal);
            break;
          case MxSAppConstants.GtHsgGTotalNom:
            constantsToLoad.push(MxSAppConstants.GtHsgGTotalNom);
            break;
          case MxSAppConstants.GtHsgGTotalQCMin:
            constantsToLoad.push(MxSAppConstants.GtHsgGTotalQCMin);
            break;
          case MxSAppConstants.GtHsgGTotalQCMax:
            constantsToLoad.push(MxSAppConstants.GtHsgGTotalQCMax);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;
        // Ensure qcLimit is numeric to prevent string concatenation issues
        var qcLimit = Number(well.GtQcLimit) || 0;
        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.GtHsgGTotal:
            value = survey.SolGt ?? NaN;
            break;
          case MxSAppConstants.GtHsgIcarusGTotal:
            value = icaValues?.CorrectedSurvey.Values != null && icaValues?.CorrectedSurvey.Values ? icaValues?.CorrectedSurvey.Values.find(v => !v.Deleted && v.CalculationType == MxSCalculationType.Ica).GTotal : NaN;
            break;
          case MxSAppConstants.GtHsgGTotalNom:
            value = survey.NomGt ?? NaN;
            break;
          case MxSAppConstants.GtHsgGTotalQCMin:
            value = survey.NomGt - qcLimit;
            break;
          case MxSAppConstants.GtHsgGTotalQCMax:
            value = survey.NomGt + qcLimit;
            break;
        }
        this.addSeriesData(this.GtvsHsgSeriesData, constant, key, value);
      })
    })

    correctedsurveys.forEach(Element => {

    });

    // Helper function to safely get HighSide value
    // Handles cases where HighSide property might be missing from backend
    const getHighSideValue = (survey: any): number | null => {
      // First, try to use the HighSide property from backend
      if (survey.HighSide !== undefined && survey.HighSide !== null) {
        return survey.HighSide;
      }

      // Fallback: Calculate HighSide manually if Gx and Gy are available
      // This matches the backend calculation: Math.Atan2(Gy, -Gx) / Math.PI * 180
      if (survey.Gx !== null && survey.Gx !== undefined &&
        survey.Gy !== null && survey.Gy !== undefined) {
        const highSide = Math.atan2(survey.Gy, -survey.Gx) * 180 / Math.PI;
        console.warn('HighSide property missing from backend, calculated manually:', {
          surveyId: survey.Id || survey.SurveyId,
          Gx: survey.Gx,
          Gy: survey.Gy,
          calculatedHighSide: highSide
        });
        return highSide;
      }

      // If neither HighSide nor Gx/Gy are available, log warning and return null
      console.error('Cannot calculate HighSide: missing both HighSide property and Gx/Gy values', {
        survey: survey
      });
      return null;
    };

    let xHsgSeries: Series = {
      name: "Hsg",
      data: correctedsurveys
        .map((x: any) => {
          const highSide = getHighSideValue(x);
          return highSide !== null ? Math.round(this.limit360(highSide) * 100) / 100 : null;
        })
        .filter((val: any) => val !== null) // Remove null values from the series

    }
    //xHsgSeries.data.sort((a, b) => a - b);

    if (this.runNumber == this.previousRun) {
      this.previousRun = this.runNumber;
    }
    //else {
    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xHsgSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xHsgSeries.data, MxSAppConstants.GtvsHsg);
  }
  public GetBhBvChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, well: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.BvMeasured,
          MxSAppConstants.BhMeasured,
          MxSAppConstants.MFMBvBzCalc,
          MxSAppConstants.MFMBhBzCalc,
          MxSAppConstants.IFR1BvBzCalc,
          MxSAppConstants.IFR1BhBzCalc,
          MxSAppConstants.IFR2BvBzCalc,
          MxSAppConstants.IFR2BhBzCalc,
          MxSAppConstants.CazBh,
          MxSAppConstants.CazBv,
          MxSAppConstants.IFR1Bh,
          MxSAppConstants.IFR1Bv,
          MxSAppConstants.IFR2Bh,
          MxSAppConstants.IFR2Bv,
          MxSAppConstants.MFMBh,
          MxSAppConstants.MFMBv,
          MxSAppConstants.SolBv,
          MxSAppConstants.SolBh,
          MxSAppConstants.NomBv,
          MxSAppConstants.NomBh,
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.BvMeasured:
            constantsToLoad.push(MxSAppConstants.BvMeasured);
            break;
          case MxSAppConstants.BhMeasured:
            constantsToLoad.push(MxSAppConstants.BhMeasured);
            break;
          case MxSAppConstants.MFMBvBzCalc:
            constantsToLoad.push(MxSAppConstants.MFMBvBzCalc);
            break;
          case MxSAppConstants.MFMBhBzCalc:
            constantsToLoad.push(MxSAppConstants.MFMBhBzCalc);
            break;
          case MxSAppConstants.IFR1BvBzCalc:
            constantsToLoad.push(MxSAppConstants.IFR1BvBzCalc);
            break;
          case MxSAppConstants.IFR1BhBzCalc:
            constantsToLoad.push(MxSAppConstants.IFR1BhBzCalc);
            break;
          case MxSAppConstants.IFR2BvBzCalc:
            constantsToLoad.push(MxSAppConstants.IFR2BvBzCalc);
            break;
          case MxSAppConstants.IFR2BhBzCalc:
            constantsToLoad.push(MxSAppConstants.IFR2BhBzCalc);
            break;
          case MxSAppConstants.CazBh:
            constantsToLoad.push(MxSAppConstants.CazBh);
            break;
          case MxSAppConstants.CazBv:
            constantsToLoad.push(MxSAppConstants.CazBv);
            break;
          case MxSAppConstants.IFR1Bh:
            constantsToLoad.push(MxSAppConstants.IFR1Bh);
            break;
          case MxSAppConstants.IFR1Bv:
            constantsToLoad.push(MxSAppConstants.IFR1Bv);
            break;
          case MxSAppConstants.IFR2Bh:
            constantsToLoad.push(MxSAppConstants.IFR2Bh);
            break;
          case MxSAppConstants.IFR2Bv:
            constantsToLoad.push(MxSAppConstants.IFR2Bv);
            break;
          case MxSAppConstants.MFMBh:
            constantsToLoad.push(MxSAppConstants.MFMBh);
            break;
          case MxSAppConstants.MFMBv:
            constantsToLoad.push(MxSAppConstants.MFMBv);
            break;
          case MxSAppConstants.SolBv:
            constantsToLoad.push(MxSAppConstants.SolBv);
            break;
          case MxSAppConstants.SolBh:
            constantsToLoad.push(MxSAppConstants.SolBh);
            break;
          case MxSAppConstants.NomBv:
            constantsToLoad.push(MxSAppConstants.NomBv);
            break;
          case MxSAppConstants.NomBh:
            constantsToLoad.push(MxSAppConstants.NomBh);
            break;
          default:
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;
        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.BvMeasured:
            value = survey.BvMeasured ?? NaN;
            break;
          case MxSAppConstants.BhMeasured:
            value = survey.BhMeasured ?? NaN;
            break;
          case MxSAppConstants.MFMBvBzCalc:
            value = mfmValues?.BvBzCalc ?? NaN;
            break;
          case MxSAppConstants.MFMBhBzCalc:
            value = mfmValues?.BhBzCalc ?? NaN;
            break;
          case MxSAppConstants.IFR1BvBzCalc:
            value = ifrValues?.BvBzCalc ?? NaN;
            break;
          case MxSAppConstants.IFR1BhBzCalc:
            value = ifrValues?.BhBzCalc ?? NaN;
            break;
          case MxSAppConstants.IFR2BvBzCalc:
            value = iifrValues?.BvBzCalc ?? NaN;
            break;
          case MxSAppConstants.IFR2BhBzCalc:
            value = iifrValues?.BhBzCalc ?? NaN;
            break;
          case MxSAppConstants.CazBh:
            value = cazValues?.Bh ?? NaN;
            break;
          case MxSAppConstants.CazBv:
            value = cazValues?.Bv ?? NaN;
            break;
          case MxSAppConstants.IFR1Bh:
            value = ifrValues?.Bh ?? NaN;
            break;
          case MxSAppConstants.IFR1Bv:
            value = ifrValues?.Bv ?? NaN;
            break;
          case MxSAppConstants.IFR2Bh:
            value = iifrValues?.Bh ?? NaN;
            break;
          case MxSAppConstants.IFR2Bv:
            value = iifrValues?.Bv ?? NaN;
            break;
          case MxSAppConstants.MFMBh:
            value = mfmValues?.Bh ?? NaN;
            break;
          case MxSAppConstants.MFMBv:
            value = mfmValues?.Bv ?? NaN;
            break;
          case MxSAppConstants.SolBv:
            value = this.getValueOrNaN(survey.RawSurvey?.CorrectedSurvey?.SolBv);
            break;
          case MxSAppConstants.SolBh:
            value = this.getValueOrNaN(survey.RawSurvey?.CorrectedSurvey?.SolBh);
            break;
          case MxSAppConstants.NomBv:
            value = this.getValueOrNaN(survey.RawSurvey?.CorrectedSurvey.NomBv);
            break;
          case MxSAppConstants.NomBh:
            value = this.getValueOrNaN(survey.RawSurvey.CorrectedSurvey.NomBh);
            break;

        }
        this.addSeriesData(this.BhAndBvSeriesData, constant, key, value);
      })
    })

    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };


    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.BhandBv);
  }

  public GetInclinationChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, well: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.GxyzInclinationName,
          MxSAppConstants.GxyInclination,
          MxSAppConstants.GzInclination,
          MxSAppConstants.IcarusGxyzInclination,
          MxSAppConstants.MWDInclination,
          MxSAppConstants.SagInclinationName,
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.GxyzInclinationName:
            constantsToLoad.push(MxSAppConstants.GxyzInclinationName);
            break;
          case MxSAppConstants.GxyInclination:
            constantsToLoad.push(MxSAppConstants.GxyInclination);
            break;
          case MxSAppConstants.GzInclination:
            constantsToLoad.push(MxSAppConstants.GzInclination);
            break;
          case MxSAppConstants.IcarusGxyzInclination:
            constantsToLoad.push(MxSAppConstants.IcarusGxyzInclination);
            break;
          case MxSAppConstants.MWDInclination:
            constantsToLoad.push(MxSAppConstants.MWDInclination);
            break;
          case MxSAppConstants.SagInclinationName:
            constantsToLoad.push(MxSAppConstants.SagInclinationName);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;
        var qcLimit = well.GtQcLimit;
        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.MWDInclination:
            value = survey.MWDInclination ?? NaN;
            break;
          case MxSAppConstants.SagInclinationName:
            value = survey.SagInclination ?? NaN;
            break;
          case MxSAppConstants.IcarusGxyzInclination:
            value = icaValues?.GxyzInclination ?? NaN
            break;
          case MxSAppConstants.GxyzInclinationName:
            value = survey.GxyzInclination ?? NaN;
            break;
          case MxSAppConstants.GxyInclination:
            value = survey.GxyInclination ?? NaN;
            break;
          case MxSAppConstants.GzInclination:
            value = survey.GzInclination ?? NaN;
            break;
        }
        this.addSeriesData(this.InclinationSeriesData, constant, key, value);
      })
    })
    this.InclinationSeriesData;

    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };

    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.Inclination);
  }
  public GetGTotalChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, well: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.GtGTotal,
          MxSAppConstants.GtIcarusGTotal,
          MxSAppConstants.GtGTotalNom,
          MxSAppConstants.GtGTotalQCMin,
          MxSAppConstants.GtGTotalQCMax,
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.GtGTotal:
            constantsToLoad.push(MxSAppConstants.GtGTotal);
            break;
          case MxSAppConstants.GtIcarusGTotal:
            constantsToLoad.push(MxSAppConstants.GtIcarusGTotal);
            break;
          case MxSAppConstants.GtGTotalNom:
            constantsToLoad.push(MxSAppConstants.GtGTotalNom);
            break;
          case MxSAppConstants.GtGTotalQCMin:
            constantsToLoad.push(MxSAppConstants.GtGTotalQCMin);
            break;
          case MxSAppConstants.GtGTotalQCMax:
            constantsToLoad.push(MxSAppConstants.GtGTotalQCMax);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;
        // Ensure qcLimit is numeric to prevent string concatenation issues
        var qcLimit = Number(well.GtQcLimit) || 0;
        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.GtGTotal:
            value = survey.SolGt ?? NaN;
            break;
          case MxSAppConstants.GtIcarusGTotal:
            value = icaValues?.CorrectedSurvey.Values != null && icaValues.CorrectedSurvey.Values ? icaValues.CorrectedSurvey.Values.find(v => !v.Deleted && v.CalculationType == MxSCalculationType.Ica).GTotal : NaN;
            break;
          case MxSAppConstants.GtGTotalNom:
            value = survey.NomGt ?? NaN;
            break;
          case MxSAppConstants.GtGTotalQCMax:
            value = survey.NomGt + qcLimit;
            break;
          case MxSAppConstants.GtGTotalQCMin:
            value = survey.NomGt - qcLimit;
            break;
        }
        this.addSeriesData(this.GTOtalSeriesData, constant, key, value);
      })
    })

    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };

    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.GTotal);
  }

  public GetNevUncertainityChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, well: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.UncertaintySigmaN,
          MxSAppConstants.UncertaintySigmaE,
          MxSAppConstants.UncertaintySigmaV,
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.UncertaintySigmaN:
            constantsToLoad.push(MxSAppConstants.UncertaintySigmaN);
            break;
          case MxSAppConstants.UncertaintySigmaE:
            constantsToLoad.push(MxSAppConstants.UncertaintySigmaE);
            break;
          case MxSAppConstants.UncertaintySigmaV:
            constantsToLoad.push(MxSAppConstants.UncertaintySigmaV);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;
        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.UncertaintySigmaN:
            value = survey.UncertaintySigmaN ?? NaN;
            break;
          case MxSAppConstants.UncertaintySigmaE:
            value = survey.UncertaintySigmaE ?? NaN;
            break;
          case MxSAppConstants.UncertaintySigmaV:
            value = survey.UncertaintySigmaV ?? NaN;
            break;
        }
        this.addSeriesData(this.NEVUncertainitySeriesData, constant, key, value);
      })
    })

    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };


    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.NEVUncertainities);
  }

  public GetHLAUncertainityChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, well: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.UncertaintySigmaH,
          MxSAppConstants.UncertaintySigmaL,
          MxSAppConstants.UncertaintySigmaA,
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.UncertaintySigmaH:
            constantsToLoad.push(MxSAppConstants.UncertaintySigmaH);
            break;
          case MxSAppConstants.UncertaintySigmaL:
            constantsToLoad.push(MxSAppConstants.UncertaintySigmaL);
            break;
          case MxSAppConstants.UncertaintySigmaA:
            constantsToLoad.push(MxSAppConstants.UncertaintySigmaA);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;
        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.UncertaintySigmaH:
            value = survey.UncertaintySigmaH ?? NaN;
            break;
          case MxSAppConstants.UncertaintySigmaL:
            value = survey.UncertaintySigmaL ?? NaN;
            break;
          case MxSAppConstants.UncertaintySigmaA:
            value = survey.UncertaintySigmaA ?? NaN;
            break;
        }
        this.addSeriesData(this.HALUncertainitySeriesData, constant, key, value);
      })
    })

    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };


    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.HLAUncertainties);
  }
  public GetHorizontalEllipseChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, well: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.UncertaintyHMajSA,
          MxSAppConstants.UncertaintyHMinSA,
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.UncertaintyHMajSA:
            constantsToLoad.push(MxSAppConstants.UncertaintyHMajSA);
            break;
          case MxSAppConstants.UncertaintyHMinSA:
            constantsToLoad.push(MxSAppConstants.UncertaintyHMinSA);
            break;

          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;
        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.UncertaintyHMajSA:
            value = survey.UncertaintyHMajSA ?? NaN;
            break;
          case MxSAppConstants.UncertaintyHMinSA:
            value = survey.UncertaintyHMinSA ?? NaN;
            break;
        }
        this.addSeriesData(this.HorizontalEllipseSeriesData, constant, key, value);
      })
    })

    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };


    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.Horizontal);
  }
  public GetEllipsoidSemiAxesChartsData(correctedsurveys: any, rawsurveys: any, runNumber: number, serialNumber: number, series: any, well: any, solutionId: any) {
    this.allChartsData = new Array<any>();
    this.runNumber = runNumber;
    this.serialNo = serialNumber;
    this.charts = [];
    correctedsurveys.forEach((survey: any) => {
      const mfmValues = _.find(survey.Values, { CalculationType: MxSCalculationType.MFM });
      const ifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IFR });
      const iifrValues = _.find(survey.Values, { CalculationType: MxSCalculationType.IIFR });
      const cazValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Caz });
      const icaValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Ica });
      const rawValues = _.find(survey.Values, { CalculationType: MxSCalculationType.Raw });
      let constantsToLoad = [];
      if (series === '') {
        constantsToLoad = [
          MxSAppConstants.UncertaintySemiAx1,
          MxSAppConstants.UncertaintySemiAx2,
          MxSAppConstants.UncertaintySemiAx3,
        ];
      }
      else {
        // Load based on the series string
        switch (series) {
          case MxSAppConstants.UncertaintySemiAx1:
            constantsToLoad.push(MxSAppConstants.UncertaintySemiAx1);
            break;
          case MxSAppConstants.UncertaintySemiAx2:
            constantsToLoad.push(MxSAppConstants.UncertaintySemiAx2);
            break;
          case MxSAppConstants.UncertaintySemiAx3:
            constantsToLoad.push(MxSAppConstants.UncertaintySemiAx3);
            break;
          default:
            // Handle default case if necessary
            break;
        }
      }
      constantsToLoad.forEach(constant => {
        let key = `${this.serialNo}-${this.runNumber}-${constant}`;
        let value;
        // Determine value based on constant
        switch (constant) {
          case MxSAppConstants.UncertaintySemiAx1:
            value = survey.UncertaintySemiAx1 ?? NaN;
            break;
          case MxSAppConstants.UncertaintySemiAx2:
            value = survey.UncertaintySemiAx2 ?? NaN;
            break;
          case MxSAppConstants.UncertaintySemiAx3:
            value = survey.UncertaintySemiAx3 ?? NaN;
            break;
        }
        this.addSeriesData(this.EllipsoidSemiAxesSeriesData, constant, key, value);
      })
    })

    const xDepthSeries: Series = {
      name: "Measured Depth",
      data: correctedsurveys.map((x: any) => Math.round(x.Depth * 100) / 100),
    };


    if (!this.solutionIdList.includes(solutionId)) {
      this.solutionIdList.push(solutionId);
      this.chartXSeriesDataObj.push(...xDepthSeries.data);
      this.previousRun = this.runNumber;
    } else {
    }
    this.addEntry(runNumber, serialNumber, xDepthSeries.data, MxSAppConstants.EllipsoidSemiAxes);
  }
  private addSeriesData<T>(
    seriesDataMap: Map<string, Map<string, number[]>>,
    mxSAppConstant: string,
    seriesName: string,
    value: number,
  ) {
    let selectedSeriesData: SeriesSelectionData = new SeriesSelectionData();
    selectedSeriesData.originalSeriesName = seriesName;
    selectedSeriesData.isInitiallySelected = true;
    this.getSeriesSelectionData(selectedSeriesData, this.runNumber.toString(), this.serialNo.toString(), mxSAppConstant);
    let lastEntryKeyelement = Array.from(seriesDataMap.keys()).pop();
    const completeMap = seriesDataMap.get(lastEntryKeyelement);
    if (!seriesDataMap.has(mxSAppConstant)) {
      seriesDataMap.set(mxSAppConstant, new Map<string, number[]>());
    }
    ;
    const subMap = seriesDataMap.get(mxSAppConstant);
    if (subMap && !subMap.has(seriesName)) {
      let data: (number | null | undefined)[] = [];
      const innerSize = subMap.size;
      if (innerSize > 0) {
        const lastEntryKey = Array.from(subMap.keys()).pop();
        const lastEntryValue = subMap.get(lastEntryKey);
        const size = lastEntryValue.length;
        // if (mxSAppConstant != 'PumpStatus')
        // data = this.GiveMeNulls(size);
        this.tempSize = size;

      }

      subMap.set(seriesName, data);
    }
    this.previousRunNumber = this.runNumber.toString();

    const seriesData = seriesDataMap.get(mxSAppConstant)?.get(seriesName);
    if (seriesData) {
      // Round the value to 2 decimal places using toFixed
      const roundedValue = (Math.round(value * 10000) / 10000).toFixed(4);
      seriesData.push(parseFloat(roundedValue));
    }
  }

  private getSeriesSelectionData(selectedSeriesData: SeriesSelectionData, runNumber: string, serialNo: string, seriesName: string) {
    selectedSeriesData.runNumber = runNumber;
    selectedSeriesData.serialNumber = serialNo;
    selectedSeriesData.seriesName = seriesName;
    if (seriesName != 'PumpStatus')
      this.seriesSelectionData.push(selectedSeriesData);
  }


  private GiveMeNulls(count: number): Array<number | null> {

    const data: Array<number | null> = [];
    for (let i = 0; i < count; i++) {
      data.push(null);
    }
    return data;
  }


  //extension methods 
  private getFactor(isDegree2Radian = true): number {
    return isDegree2Radian ? Math.PI / 180.0 : 180.0 / Math.PI;
  }

  private degree2Radian(item: number): number {
    return item * this.getFactor(true);
  }

  private limit360(value: number): number {
    let num: number = value % 360.0;
    if (num < 0.0) {
      num += 360.0;
    }
    return num;
  }
  //-----------------------------------------Azimuth------------------------------------------------------------------
  private getAzRSSMinValues(correctedSurvey: any): any {
    const correctedSurveyValues: any = {};
    correctedSurveyValues.AzRSSMin = parseFloat(correctedSurvey.SolAzm ?? 'NaN') -
      parseFloat(correctedSurvey.AzRssDynamicLimit ?? 'NaN');
    return correctedSurveyValues;
  }
  private getAzRSSMaxValues(correctedSurvey: any): any {
    const correctedSurveyValues: any = {};
    correctedSurveyValues.AzRSSMax = parseFloat(correctedSurvey.SolAzm ?? 'NaN') +
      parseFloat(correctedSurvey.AzRssDynamicLimit ?? 'NaN');
    return correctedSurveyValues;
  }

  //-----------------------------------------BtDip--------------------------------------------------------------------
  private getNomBtDipQCMaxLimitValues(correctedSurvey: any): any {

    const correctedSurveyValues: any = {};
    correctedSurveyValues.BtDipNomMax = (correctedSurvey.NomBtDip ?? NaN) + (correctedSurvey.BtDipLimit ?? NaN);
    return correctedSurveyValues;
  }

  //------------------------------------------------------------------BTotal-----------------------------------------------------------------------
  private getNomBTotalQCLimitsValues(correctedSurvey: any): any {
    const correctedSurveyValues: any = {};
    correctedSurveyValues.BTotalNomMin = (correctedSurvey.NomBt ?? NaN) - (correctedSurvey.BtLimit ?? NaN);
    correctedSurveyValues.BTotalNomMax = (correctedSurvey.NomBt ?? NaN) + (correctedSurvey.BtLimit ?? NaN);
    return correctedSurveyValues;
  }

  getCorrectedSurveyValuesByCalculationType(correctedSurvey: any, type: MxSCalculationType): CorrectedSurveyValues {
    const foundItem = correctedSurvey.Values.find(item => item.CalculationType === type && item.State !== MxSState.Deleted);
    return foundItem !== undefined ? foundItem : null;

  }

  private getMFMBTotalQCLimitsValues(correctedSurvey: any): any {

    var correctedSurveyValues = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.MFM);
    if (correctedSurveyValues == null) {
      correctedSurveyValues = new CorrectedSurveyValues();
      correctedSurveyValues.CalculationType = MxSCalculationType.MFM;
    }
    correctedSurveyValues.BTotalMFMQCMax = (correctedSurveyValues.BTotal) + (correctedSurvey.BtLimit ?? 0);
    correctedSurveyValues.BTotalMFMQCMin = (correctedSurveyValues.BTotal) - (correctedSurvey.BtLimit ?? 0);
    return correctedSurveyValues;
  }

  private getIFRBTotalQCLimitsValues(correctedSurvey: any): any {

    var correctedSurveyValues = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.IFR);
    if (correctedSurveyValues == null) {
      correctedSurveyValues = new CorrectedSurveyValues();
      correctedSurveyValues.CalculationType = MxSCalculationType.IFR;
    }
    correctedSurveyValues.BTotalIFRQCMax = (correctedSurveyValues.BTotal) + (correctedSurvey.BtLimit ?? 0);
    correctedSurveyValues.BTotalIFRQCMin = (correctedSurveyValues.BTotal) - (correctedSurvey.BtLimit ?? 0);
    return correctedSurveyValues;
  }

  private getIIFRBTotalQCLimitsValues(correctedSurvey: any): any {
    // const correctedSurveyValues: any = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.IIFR) || { CalculationType: MxSCalculationType.IIFR }
    var correctedSurveyValues = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.IIFR);
    if (correctedSurveyValues == null) {
      correctedSurveyValues = new CorrectedSurveyValues();
      correctedSurveyValues.CalculationType = MxSCalculationType.IIFR;
    }
    correctedSurveyValues.BTotalIIFRQCMax = correctedSurveyValues.BTotal + (correctedSurvey.BtLimit ?? 0);
    correctedSurveyValues.BTotalIIFRQCMin = correctedSurveyValues.BTotal - (correctedSurvey.BtLimit ?? 0);
    return correctedSurveyValues;
  }

  //-----------------------------------------------------Dip--------------------------------------------------------------------------------
  private getNomDipQCLimitValues(correctedSurvey: any): any {
    const correctedSurveyValues: any = {};
    correctedSurveyValues.DipNomMin = (correctedSurvey.NomDip ?? 0) - (correctedSurvey.DipLimit ?? 0);
    correctedSurveyValues.DipNomMax = (correctedSurvey.NomDip ?? 0) + (correctedSurvey.DipLimit ?? 0);
    return correctedSurveyValues;
  }

  private getMFMDipQCLimitValues(correctedSurvey: any): any {
    // const correctedSurveyValues: any = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.MFM) || { CalculationType: MxSCalculationType.MFM }
    var correctedSurveyValues = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.MFM);
    if (correctedSurveyValues == null) {
      correctedSurveyValues = new CorrectedSurveyValues();
      correctedSurveyValues.CalculationType = MxSCalculationType.MFM;
    }
    correctedSurveyValues.DipMFMQCMin = (correctedSurveyValues.Dip) - (correctedSurvey.DipLimit ?? 0);
    correctedSurveyValues.DipMFMQCMax = (correctedSurveyValues.Dip) + (correctedSurvey.DipLimit ?? 0);
    return correctedSurveyValues;
  }

  private getIFRDipQCLimitValues(correctedSurvey: any): any {
    // const correctedSurveyValues: any = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.IFR) || { CalculationType: MxSCalculationType.IFR }
    var correctedSurveyValues = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.IFR);
    if (correctedSurveyValues == null) {
      correctedSurveyValues = new CorrectedSurveyValues();
      correctedSurveyValues.CalculationType = MxSCalculationType.IFR;
    }
    correctedSurveyValues.DipIFRQCMin = (correctedSurveyValues.Dip) - (correctedSurvey.DipLimit ?? 0);
    correctedSurveyValues.DipIFRQCMax = (correctedSurveyValues.Dip) + (correctedSurvey.DipLimit ?? 0);
    return correctedSurveyValues;
  }

  private getIIFRDipQCLimitValues(correctedSurvey: any): any {
    //const correctedSurveyValues: any = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.IIFR) || {CalculationType: MxSCalculationType.IIFR}
    var correctedSurveyValues = this.getCorrectedSurveyValuesByCalculationType(correctedSurvey, MxSCalculationType.IIFR);
    if (correctedSurveyValues == null) {
      correctedSurveyValues = new CorrectedSurveyValues();
      correctedSurveyValues.CalculationType = MxSCalculationType.IIFR;
    }
    correctedSurveyValues.DipIIFRQCMin = (correctedSurveyValues.Dip) - (correctedSurvey.DipLimit ?? 0);
    correctedSurveyValues.DipIIFRQCMax = (correctedSurveyValues.Dip) + (correctedSurvey.DipLimit ?? 0);
    return correctedSurveyValues;
  }

  private getValueOrNaN(value: Number | null | undefined): Number {
    if (value !== null && value !== undefined) {
      return value;
    }
    return NaN;
  }
  public addEntry(runNumber: number, serialNumber: number, xDepthSeries: (number | null)[], selectedChart: string): void {
    if (selectedChart) {
      if (!this.xseriesforparticularrun[selectedChart]) {
        // Initialize the chart if it doesn't exist
        this.xseriesforparticularrun[selectedChart] = {};
      }

      // Use composite key: RunNumber-SerialNumber
      const runKey = `${runNumber}-${serialNumber}`;

      const depthRange = xDepthSeries.filter(d => d !== null);
      const minDepth = depthRange.length > 0 ? Math.min(...depthRange) : null;
      const maxDepth = depthRange.length > 0 ? Math.max(...depthRange) : null;
      
      if (this.xseriesforparticularrun[selectedChart][runKey]) {
        // Concatenate all X values without deduplication to maintain 1:1 correspondence with Y values.
        // When a run has multiple solutions, each solution's surveys contribute Y values via addSeriesData().
        // The X-axis must preserve duplicates so that mergeArrays() pairs X and Y by matching indices.
        const existingValues = this.xseriesforparticularrun[selectedChart][runKey];
        this.xseriesforparticularrun[selectedChart][runKey] = existingValues.concat(xDepthSeries);
      } else {
        // Add new run with values if it doesn't exist
        this.xseriesforparticularrun[selectedChart][runKey] = xDepthSeries;
      }
    }
  }

}




export class NumberArray {
  public doubleData: number[] = [];

  constructor() {
    this.doubleData = [];
  }
}

//models 
export class Series {

  name: string = '';
  data?: number[] = [];
  type?: string = 'line';
  runNumber?: number;
  serialNo?: number;
}

export class MxSChart {
  Title: string = '';
  XAxisSeries: Series[] = [];
  YAxisSeries: Series[] = [];
}





