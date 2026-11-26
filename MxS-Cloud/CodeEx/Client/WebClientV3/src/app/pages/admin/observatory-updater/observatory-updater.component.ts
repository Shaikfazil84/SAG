import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';
import { catchError, of } from 'rxjs';
import { BgsWebsite } from 'src/app/models/Admin/BgsWebsite';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-observatory-updater',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,NzFormModule,NzSelectModule,NzDatePickerModule,NzModalModule,
            NzIconModule,NzInputModule,NzCheckboxModule,NzButtonModule,NzToolTipModule,DraggableModalDirective],
  templateUrl: './observatory-updater.component.html',
  styleUrl: './observatory-updater.component.less'
})

export class ObservatoryUpdaterComponent {

  // public observatoryForm: UntypedFormGroup;
  // public bgsWebsiteData: BgsWebsite[] = [];
  // public bgsWebsiteRawData: BgsWebsite[] = [];
  // public observatoryStations: any[] = [];
  public obsMessage: any;
  public isObsMessageModal: boolean = false;

  constructor(
    private fb: UntypedFormBuilder,
    private _communicationService: CommunicationService,
    private _notification: NzNotificationService,
    public _internalUserCommonService: InternalUserCommonService,
    public _adminJsonService: AdminJsonService
  ) {

  }

  ngOnInit(): void {
    // this._adminJsonService.observatoryForm = this.initObservatoryForm();
    // this.getBgsWebsite();
    // this.getObservatoryStation();
  }

  public initObservatoryForm() {
    const currentDate = new Date();
    const currentTime = currentDate.toLocaleTimeString();
    const yesterday = new Date(currentDate.getTime() - 86400000);
    const form = this.fb.group({
      BgsWebsiteId: ["", Validators.required],
      ObservatoryId: [""],
      StartDate: [yesterday.toISOString(), Validators.required],
      EndDate: [currentDate.toISOString(), Validators.required],
      UTCStartTime: [currentTime],
      UTCEndTime: [currentTime],
      Name: [""],
      showActiveObservatory: [true]
    })

    return form;
  }


  // private getBgsWebsite() {
  //   this.fetchData("/observatories/websites", (data: BgsWebsite[]) => {
  //     this.bgsWebsiteData = data;
  //     this.bgsWebsiteRawData = data;

  //     this.observatoryForm.controls["BgsWebsiteId"].setValue(this.bgsWebsiteData[0].Id)     
  //     const activeWebsite = this.bgsWebsiteData.find(website => website.SiteStatus === 'Active');
  //     if (activeWebsite) {
  //       this.observatoryForm.controls["BgsWebsiteId"].setValue(activeWebsite.Id);
  //     }
  //   });
  // }

  // private fetchData(endpoint: string, successCallback: (data: any) => void) {
  //   loadingServiceShow(1, 'addwellbtn', true, 'Fetching Observatory Updater');
  //   this._communicationService.getAdminData(endpoint).pipe(
  //     catchError(error => {
  //       loadingServiceHide('addwellbtn');
  //       this._notification.error('', error.message, {
  //         nzClass: 'notification-class',
  //         nzPlacement: 'topRight',
  //         nzDuration: 2000,
  //       });
  //       return of(null);
  //     })
  //   ).subscribe(response => {
  //     loadingServiceHide('addwellbtn');
  //     if (response && response.Success === true) {
  //       successCallback(response.Data);
  //     } else {
  //       if (response) {
  //         this._notification.error('', response._messages, {
  //           nzClass: 'notification-class',
  //           nzPlacement: 'topRight',
  //           nzDuration: 2000,
  //         });
  //         return;
  //       }
  //     }
  //   });
  // }

  onObserStationChange(stationID: string): void {
    this._communicationService.getBgsStartAndEndObservatoryReadingDate(stationID).subscribe((observatory: any) =>{
      if (observatory.Success) {
        if (observatory.Data.StartTime) {
          const startDate = new Date(observatory.Data.StartTime);
          this._adminJsonService.observatoryForm.controls['StartDate'].setValue(startDate.toISOString());
          this._adminJsonService.observatoryForm.controls['UTCStartTime'].setValue(this.formatTimeWithAMPM(startDate));
        }
        if (observatory.Data.EndTime) {
          const endDate = new Date(observatory.Data.EndTime);
          this._adminJsonService.observatoryForm.controls['EndDate'].setValue(endDate.toISOString());
          this._adminJsonService.observatoryForm.controls['UTCEndTime'].setValue(this.formatTimeWithAMPM(endDate));
        }
      }
    })
  }

  // Helper function to format time with AM/PM
  formatTimeWithAMPM(date: Date): string {
    let hours = date.getHours(); // Use getHours instead of getUTCHours for local time
    const minutes = date.getMinutes();
    const seconds = date.getSeconds();
    const ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12;
    hours = hours ? hours : 12;
    const hoursStr = hours < 10 ? '0' + hours : hours; 
    const minutesStr = minutes < 10 ? '0' + minutes : minutes;
    const secondsStr = seconds < 10 ? '0' + seconds : seconds;
    return hoursStr + ':' + minutesStr + ':' + secondsStr + ' ' + ampm;
  }

  public selectedObservatoryStation: any = null; 

  onShowObservatory(checked: boolean) {
    this._adminJsonService.getObservatoryStation(checked);
  }

  onResetObservatory(){
    this._adminJsonService.observatoryForm.controls["ObservatoryId"].setValue('');
  }

  onUpdateObservatory(): void {
    // loadingServiceShow(1, 'addwellbtn', true, 'Updating');
    const form = this._adminJsonService.observatoryForm;
    const StartDateValue = form.get('StartDate').value;
    const EndDateValue = form.get('EndDate').value;

    if (StartDateValue && StartDateValue instanceof Date) {
      form.patchValue({
        StartDate: new Date(StartDateValue),
        UTCStartTime: StartDateValue.toISOString().slice(11, 19)
      });
    }

    if (EndDateValue && EndDateValue instanceof Date) {
      form.patchValue({
        EndDate: new Date(EndDateValue),
        UTCEndTime: EndDateValue.toISOString().slice(11, 19)
      });
    }

    const payload = {};
    Object.keys(form.controls).forEach(key => {
      payload[key] = form.controls[key].value;
    })

    delete payload['UTCStartTime']
    delete payload['UTCEndTime']
    delete payload['showActiveObservatory']
    delete payload['bgswebsiteId']

    loadingServiceShow(1, 'addwellbtn', true, `Updating Station ${payload['Name']}`);
    this._communicationService.updatedObs(payload).subscribe((data: any) => {
      if (data) {
        this.showObsMessageModal();
        let messagesArray = data._messages[0].split('\n');
        messagesArray.filter(message => message.trim() !== '');
        this.obsMessage = messagesArray
        loadingServiceHide('addwellbtn');

      }
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err)
    })
  }

  showObsMessageModal(): void {
    this.isObsMessageModal = true;
  }
  closeObsMessageModal(): void {
    this.isObsMessageModal = false;
  }

  formatMessage(message: string): string {
    return message.trim();
  }
  
}
