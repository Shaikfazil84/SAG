import { EventEmitter, Injectable } from '@angular/core';
import { CommunicationService } from './communication.service';
import { NzNotificationService } from 'ng-zorro-antd/notification';


@Injectable({
  providedIn: 'root'
})
export class ObservatoryService {
  public observatoryReadings: any[] = [];
  public dipValues: number[] = [];
  public bTotalValues: number[] = [];
  public decValues: number[] = [];
  public dateTimeValues: any[] = [];
  public chartDataMap: Map<string, number[]> = new Map();
  public mergerdSeries:Array<any> = new Array<any>;
  public yseries:Array<any> =  new Array<any>;
  public isChartDataChange :EventEmitter<boolean> = new EventEmitter<boolean>();

  public isChartVisible: boolean = false;
  public isDataVisible: boolean = false;
  public isChartSelectEnabled: boolean = false;
  public selDescription:string = "";
  public selOption:string="";
  public selectedObservatoryId: any = null;
  public selectedObservatoryData: any = null;
  public resetChartAxisRange: boolean = false;

  constructor(private _communicationService: CommunicationService, private _notification: NzNotificationService) {
    
  }

   ngOnInit() {
    this.mergerdSeries = [];
  }

 public async updateObservatoryReadings(stationId: any, startDate: Date, endDate: Date) {
    const request: any = {
      StationId: stationId,
      StartTime: new Date(startDate).toUTCString(),
      EndTime: new Date(endDate).toUTCString()
    };

    if (!this.validateQueryParameters(startDate,endDate)) {
      this._notification.error('', "Start Time should be less than End Time", {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
    }
    else {
        const observatoryReadings: any = await this._communicationService.getObservatoryReadings(request)
        .toPromise();
          if (observatoryReadings.Success && observatoryReadings.Data) {
            this.observatoryReadings = observatoryReadings.Data;

            this.observatoryReadings.sort((x: any, y: any) => {
              if (x.DateTime > y.DateTime) return 1;
              if (x.DateTime < y.DateTime) return -1;
              return 0;
            });

            this.buildChartseries(this.observatoryReadings);
          }
        
    }
  }

  public validateQueryParameters(startDate: Date, endDate: Date) {
    const startValue = new Date(startDate);
    const startTime = new Date(startDate);
    startValue.setHours(startTime.getHours(), startTime.getMinutes(), startTime.getSeconds(), startTime.getMilliseconds());

    const endValue = new Date(endDate);
    const endTime = new Date(endDate);
    endValue.setHours(endTime.getHours(), endTime.getMinutes(), endTime.getSeconds(), endTime.getMilliseconds());

    return startValue < endValue;
  }

  public buildChartseries(observatoryReadings: any[]) {
    // Clear previous data
    this.dipValues = [];
    this.bTotalValues = [];
    this.decValues = [];
    this.dateTimeValues = [];
    
    observatoryReadings.forEach(reading => {
      if (reading.Dip !== undefined) {
        this.dipValues.push(reading.Dip);
      }
      if (reading.BTotal !== undefined) {
        this.bTotalValues.push(reading.BTotal);
      }
      if (reading.Declination !== undefined) {
        this.decValues.push(reading.Declination);
      }
      if (reading.DateTime !== undefined) {
        this.dateTimeValues.push(reading.DateTime);
      }
    });

    this.chartDataMap.set('BTotal', this.bTotalValues);
    this.chartDataMap.set('Dip', this.dipValues);
    this.chartDataMap.set('Declination', this.decValues);

    this.onChartSelection('BTotal');
  }

  public onChartSelection(selectedChart: string = 'BTotal'): void {
    const dataToMerge = this.chartDataMap.get(selectedChart) || [];
    const dateTimeToMerge = this.dateTimeValues;
    this.yseries = dataToMerge;
    const mergedData = this.mergeArrays(dateTimeToMerge, dataToMerge);
    this.mergerdSeries = mergedData;
    this.selOption = selectedChart;
    this.isChartDataChange.emit(true);
  }

  private mergeArrays(arr1: string[], arr2: (number | null)[]): (string | number | null)[][] {
    const merged: (string | number | null)[][] = [];
    const minLength = Math.min(arr1.length, arr2.length);
    for (let i = 0; i < minLength; i++) {
      merged.push([arr1[i], arr2[i]]);
    }
    return merged;
  }


}
