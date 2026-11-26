import { Injectable } from '@angular/core';
import { ChartService, Series } from './chart.service'; // Adjust the path as needed
import { MxSState } from '../enums/MxSState';
import { MxSSurveyStatus } from '../enums/MxSSurveyStatus';

@Injectable({
  providedIn: 'root',
})
export class ChartHelperService {
  private readonly FEETTOMETRIC: number = 0.3048;

  public chartNameArr: Array<any> = [
    {
      name: 'Azimuth',
      value: 0,
    },
    {
      name: 'BT Dip',
      value: 1,
    },
    {
      name: 'BTotal',
      value: 2,
    },
    {
      name: 'Declination',
      value: 3,
    },
    {
      name: 'Dip',
      value: 4,
    },
    {
      name: 'Gt vs Hsg',
      value: 5,
    },
    {
      name: 'Bh & Bv',
      value: 6,
    },
    {
      name: 'Inclination',
      value: 7,
    },
    {
      name: 'GTotal',
      value: 8,
    },
    {
      name: 'NEV Uncertainties',
      value: 9,
    },
    {
      name: 'HLA Uncertainties',
      value: 10,
    },
    {
      name: 'Horizontal Ellipse Semi Axes',
      value: 11,
    },
    {
      name: 'Ellipsoid Semi Axes',
      value: 12,
    }

  ]
  
  constructor(private chartService: ChartService) {}

  addChartsData(
    well: any,
    selectedKeys: any,
    selectedParentKeysWithSeries: Map<string, string[]>
  ) {
    this.cleartheChartsData();
    const runKeys = selectedKeys.split(',');
    
    const sortedRuns = [...(well?.Runs || [])].sort((r1: any, r2: any) => r1.RunNumber - r2.RunNumber);
    for (const key of runKeys) {
      for (const run of sortedRuns) {
        if (key == run.RunNumber || key == 'all') {
          this.getCorrectedSurveys(run, '',well);
        }
      }
    }

    const length = selectedParentKeysWithSeries.size;
    if (length > 0) {
      selectedParentKeysWithSeries.forEach((value: string[], key: string) => {
        for (const run of sortedRuns) {
          value.forEach(element => {
            if (key == run.RunNumber) {
              this.getCorrectedSurveys(run, element.split('-')[1],well);
            }
          });
        }
      });
    } else if (selectedKeys != 'all' && runKeys.length == 0) {
      if (!this.isAllNumbers(selectedKeys)) {
        for (const run of sortedRuns) {
          this.getCorrectedSurveys(run, '', well);
        }
      }
    }

    this.chartService.previousRun = 0;
  }



  getCorrectedSurveys(run: any, series: any,well:any): any {
    const solutionDictionary: Map<number, any[]> = new Map<number, any[]>();
    let rawsurveys = run.RawSurveys;
    let solutions = this.GetValidSolutions(run);

    solutions.forEach(solution => {
      var correctedSurveys = this.getCorrectedSurveysForSolution(solution, rawsurveys);
      const minDepth = Math.min(...correctedSurveys.map(item => item.Depth));

      if (!isNaN(minDepth)) {
        if (!solutionDictionary.has(minDepth)) {
          solutionDictionary.set(minDepth, []);
        }
        solutionDictionary.get(minDepth)!.push(solution);
      }
    });

    const result: any[] = [];
    const sortedKeys = Array.from(solutionDictionary.keys()).sort((a, b) => a - b);

    for (const key of sortedKeys) {
      result.push(...solutionDictionary.get(key)!);
    }

    const allChartData: any[] = [];

    result.forEach(solution => {
      var correctedSurveysForAnalysis = this.getCorrectedSurveysForSolution(solution, rawsurveys);
      correctedSurveysForAnalysis.sort((a: any, b: any) => {
        if (a.Depth !== b.Depth) {
          return a.Depth - b.Depth;
        }
        return a.DateTime - b.DateTime;
      });

      const filteredSurveys = correctedSurveysForAnalysis.filter((item: any) => {
        return this.isProcessedSurvey(item);
      });
      this.chartNameArr.forEach(element=>{
        this.getChartData(run, filteredSurveys, series, solution,well,element.value);
      })
      const chartData = 
      this.chartService.AzimuthSeriesData;
      allChartData.push(chartData);
    }); 

    return allChartData;
  }

  private getChartData(run: any, filteredSurveys: any[], series: any, solution: any,well:any,chartName) {
    switch (chartName) {
      case 0:
        return this.chartService.GetAzimuthChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series, solution.Id);
      case 1:
        return this.chartService.GetBtDipChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series, solution.Id);
      case 2:
        return this.chartService.GetBTotalChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series, solution.Id);
      case 3:
        return this.chartService.GetDeclinationChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series, solution.Id);
      case 4:
        return this.chartService.GetDipChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series, solution.Id);
      case 5:
        return this.chartService.GetGtvsHsgChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series, well, solution.Id);
      case 6:
        return this.chartService.GetBhBvChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series,well, solution.Id);
      case 7:
        return this.chartService.GetInclinationChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series,well, solution.Id);
      case 8:
        return this.chartService.GetGTotalChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series,well, solution.Id);
      case 9:
        return this.chartService.GetNevUncertainityChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series,well, solution.Id);
      case 10:
        return this.chartService.GetHLAUncertainityChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series,well, solution.Id);
      case 11:
        return this.chartService.GetHorizontalEllipseChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series,well, solution.Id);
      case 12:
        return this.chartService.GetEllipsoidSemiAxesChartsData(filteredSurveys, run.RawSurveys, run.RunNumber, run.SerialNumber || '', series,well, solution.Id);
      default:
        throw new Error('Invalid chart name');
    }
  }

  private isAllNumbers(value: string): boolean {
    return /^\d+$/.test(value);
  }

  GetValidSolutions(run: any): any {
    return run.Solutions.filter(solution =>
      solution.State !== MxSState.Deleted
    );
  }

  getCorrectedSurveysForSolution(solution: any, rawSurveys: any): any {
    let result: any = [];
    rawSurveys.forEach(survey => {
      if (survey.SolutionId !== null && survey.SolutionId === solution.Id) {
        if (survey.CorrectedSurvey !== null && !this.isShortSurvey(survey)) {
          result.push(survey.CorrectedSurvey);
        }
      }
    });
    return result;

  }

  isShortSurvey(rawSurvey: any): boolean {
    const values: (number | null)[] = [rawSurvey.Bx, rawSurvey.By, rawSurvey.Bz, rawSurvey.Gx, rawSurvey.Gy, rawSurvey.Gz];
    return this.isAllNull(values);
  }

  isAllNull(list: (number | null)[]): boolean {
    return list.every(item => item === null);
  }

  private isProcessedSurvey(survey: any, includeShortSurveys: boolean = false): boolean {

    let result: boolean = survey.RawSurvey != null
      && survey.SurveyStatus != MxSSurveyStatus.Error
      && survey.SurveyStatus != MxSSurveyStatus.WaitObs
      && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver5Minutes
      && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver10Minutes
      && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver20Minutes;

    if (!includeShortSurveys) {
      result = result
        && survey.RawSurvey.Depth > 0
        && survey.SurveyStatus != MxSSurveyStatus.New;
    }
    return result;
  }

  public getDataSeries() {
    let chart = [];
    let allChartsData = [];
    let YseriesData = new Map<string, number[]>();
  
    // Array of all series data from the chart service
    const seriesDataMapping = [
      this.chartService.AzimuthSeriesData,
      this.chartService.BtDipSeriesData,
      this.chartService.BTotalSeriesData,
      this.chartService.DeclinationSeriesData,
      this.chartService.DipSeriesData,
      this.chartService.GtvsHsgSeriesData,
      this.chartService.BhAndBvSeriesData,
      this.chartService.InclinationSeriesData,
      this.chartService.GTOtalSeriesData,
      this.chartService.NEVUncertainitySeriesData,
      this.chartService.HALUncertainitySeriesData,
      this.chartService.HorizontalEllipseSeriesData,
      this.chartService.EllipsoidSemiAxesSeriesData,
    ];
  
    // Loop through chartNameArr to process each chart
    this.chartNameArr.forEach((chartInfo, index) => {
      YseriesData.clear(); // Clear the map before processing each series
      
      seriesDataMapping[index].forEach(series => {
        series.forEach((value, key) => {
          YseriesData.set(key, value);
        });
      });
  
      // Push the series data to the chart array with the title from chartNameArr
      this.pushSeriesData(YseriesData, chart, chartInfo.name);
    });
  
    allChartsData.push(...chart);
  
    return allChartsData;
  }

  /**
   * Get series selection data from chart service
   * Returns a copy to prevent reference issues
   */
  public getSeriesSelectionData(): any[] {
    return this.chartService.seriesSelectionData ? [...this.chartService.seriesSelectionData] : [];
  }
  
  private pushSeriesData(YseriesData: Map<string, number[]>, chart: any[], title: string) {
    let seriesData: Series[] = [];
  
    YseriesData.forEach((value, key) => {
      seriesData.push({
        name: key,
        data: value,
      });
    });
  
    chart.push({
      Title: title, // Use the title provided for each series
      YAxisSeries: seriesData,
      XAxisSeries: this.chartService.chartXSeriesDataObj,
      XSeriesBasedOnRun: this.chartService.xseriesforparticularrun
    });
    // this.chartService.xseriesforparticularrun = {};
  }

  private cleartheChartsData(){
    this.chartService.AzimuthSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.BtDipSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.BTotalSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.DeclinationSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.DipSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.GtvsHsgSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.BhAndBvSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.InclinationSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.GTOtalSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.NEVUncertainitySeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.HALUncertainitySeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.HorizontalEllipseSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.EllipsoidSemiAxesSeriesData = new Map<string, Map<string, number[]>>();
    this.chartService.solutionIdList = [];
    this.chartService.xseriesforparticularrun = {};
    //---------------------------------------------------------------------------------------------------
    this.chartService.chartXSeriesDataObj = [];
    // this.chartXSeriesData = [];
    this.chartService.seriesSelectionData = [];
    this.chartService.previousRunNumber = '';
    this.chartService.tempSize = 0;
    //this.charts = [];
   // this.RunNullCountArrays = [];
    this.chartService.RunNullCountArrays = [];
  }

 
}
