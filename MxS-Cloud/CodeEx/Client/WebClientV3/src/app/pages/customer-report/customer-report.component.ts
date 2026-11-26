import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableModule } from 'ng-zorro-antd/table';
import { ReportParameters } from 'src/app/models/CustomerReport/ReportParameters';
import { KeyValueUnsortedPipe } from 'src/app/pipes/keyvaluesort';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-customer-report',
  standalone: true,
  imports: [CommonModule,NzFormModule,ReactiveFormsModule,FormsModule,NzSelectModule,NzCheckboxModule,NzCollapseModule,
    NzTableModule,NzInputModule,NzButtonModule,KeyValueUnsortedPipe,NzEmptyModule],
  templateUrl: './customer-report.component.html',
  styleUrl: './customer-report.component.less'
})
export class CustomerReportComponent implements OnInit, AfterViewInit, OnDestroy {
  private destroy$ = new Subject<void>();

  public form: FormGroup;
  public customerForm: FormGroup;
  public value: number;
  public imageUrls: string[] = [];
  public imageUrl: string | ArrayBuffer | null = null;
  public wellListMap: any;
  public wellIdsList: any;
  public wellNameList: any;
  public currentWellId: any;
  public selectedWellId: any;
  public imageSettingsArr: any;
  public reportChartData: any = [];
  public selectedTemplateId: any = null;
  public templateListArr: Array<any> = new Array<any>();

  public checked: boolean = true;
  public imageSettingsVisible: boolean = false;
  public chartSettingsVisible: boolean = false;

  constructor(
    private _communicationService: CommunicationService,
    private _internalUserCommonService: InternalUserCommonService,
    public _commonService: CommonService,
    public fb: FormBuilder,
    private _notification: NzNotificationService
  ) { }

  ngOnInit(): void {
    this.customerForm = this.fb.group({
      Template: [""],
      Save: [""],
    });
  }

  public wellListData() {
    if (this._internalUserCommonService.internalWellListArr.length > 0) {
      // Get pinned wells from localStorage
      const listOfPinnedWells: { Id: number, Name: string }[] = 
        JSON.parse(localStorage.getItem('listOfPinnedWells')) || [];
      
      // Filter wells to show only pinned wells (not just locked by current user)
      const pinnedWellIds = new Set(listOfPinnedWells.map(w => w.Id));
      const pinnedWells = this._internalUserCommonService.internalWellListArr.filter(element => {
        return pinnedWellIds.has(element.Id);
      });
      
      this.wellNameList = [...pinnedWells.map(element => element.Name)];
      this.wellIdsList = [...pinnedWells.map(element => element.Id)];
      
      // Create wellListMap BEFORE calling onWellIdChanges
      this.wellListMap = pinnedWells.reduce((map, element) => {
        map[element.Name] = element.Id;
        return map;
      }, {});
      
       if (this.wellNameList && this.wellNameList.length > 0) {
        // Find the active well from the internal well list
        const activeWell = this._internalUserCommonService.internalWellListArr.find(w => 
          w.isActiveWell === true
        );
        
        if (activeWell) {
          const activeWellIndex = pinnedWells.findIndex(w => w.Id === activeWell.Id);
          if (activeWellIndex !== -1) {
            this.selectedWellId = this.wellNameList[activeWellIndex];
            this.currentWellId = this.wellIdsList[activeWellIndex];
          } else {
            this.selectedWellId = this.wellNameList[0];
            this.currentWellId = this.wellIdsList[0];
          }
        } else {
          this.selectedWellId = this.wellNameList[0];
          this.currentWellId = this.wellIdsList[0];
        }
        this.onWellIdChanges(this.selectedWellId);
      }
     
      this.getMasterTemplate();
    }
  }

  // Template Api
  public getMasterTemplate() {
    this._communicationService.getMasterTemplates()
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: any) => {
        if (data.Data) {
          this.templateListArr = data.Data;
          if (this.templateListArr.length > 0) {
            this.selectedTemplateId = this.templateListArr[0].Id;
            this.customerForm.patchValue({
              Template: this.templateListArr[0].Id
            });
            // Load images after template is set
            this.getImagesForTemplates();
          }
        }
      }, (err) => {
        this._internalUserCommonService.errorHandeling(err);
      });
  }

  public onTemplateChange(templateId: string) {
    this.selectedTemplateId = templateId;
    this.getImagesForTemplates();
  }

  public onWellIdChange(wellId: string) {
    this.selectedWellId = wellId;
    this.getImagesForTemplates();
  }

  public getImagesForTemplates() {
    // Clear previous images when fetching for a different well
    this.imageUrls = [];
    
    let templateImagePayload: any = [
      this.selectedTemplateId
    ];
    this._communicationService.getImagesForTemplates(templateImagePayload, this.wellListMap[this.selectedWellId])
      .pipe(takeUntil(this.destroy$))
      .subscribe((template: any) => {
        this.imageSettingsArr = template.Data[this.selectedTemplateId];
        
        // Populate imageUrls with existing images from the backend
        if (this.imageSettingsArr && this.imageSettingsArr.length > 0) {
          this.imageUrls = this.imageSettingsArr.map((imageData, index) => {
            // Check if image exists - use base64 Data from backend
            if (imageData.Data) {
              return `data:image/png;base64,${imageData.Data}`;
            } else if (imageData.FullPath) {
              return imageData.FullPath;
            } else if (imageData.DisplayPath) {
              return imageData.DisplayPath;
            } else if (imageData.Url) {
              return imageData.Url;
            }
            return null; // No image uploaded yet for this position
          });
        }
        
        this.getChartSettingsTemplate();
      });
  }
  
  public getChartSettingsTemplate() {
    let templatePayload: any = [
      this.selectedTemplateId
    ];
    this._communicationService.getChartsettingsTemplate(templatePayload)
      .pipe(takeUntil(this.destroy$))
      .subscribe((customerReport: any) => {
        if (customerReport) {
          let data = Object.values(customerReport.Data);
          let mapData = new Map(Object.entries(data[0]));
          if (mapData instanceof Map) {
            this.reportChartData = this.sortMapByProperty(mapData, "$id");
          }
        }
      });
  }

  sortMapByProperty(map: Map<string, any>, property: string): Map<string, any> {
    return new Map([...map.entries()].sort((a, b) => {
      if (a[1][property] < b[1][property]) {
        return -1;
      } else if (a[1][property] > b[1][property]) {
        return 1;
      } else {
        return 0;
      }
    }));
  }

  getTemplateName(data) {
    let index = this.templateListArr.findIndex(t => t.Id == data.TemplateId);
    if (index > -1) {
      return this.templateListArr[index].TemplateName;
    }
  }

  public imagesUploaded(): boolean {
    return this.imageSettingsArr.every((imageData, index) => !!this.imageUrls[index]);
  }

  // Generate Report api
  public getGenerateReportTemplates(): void {
    if (!this.imagesUploaded()) {
      this._notification.error('Error', 'Error on report generation.ErrorType.MissingImage');
      return;
    }
    loadingServiceShow(1, 'addwellbtn', true, 'Generating Report');
    let payload = new ReportParameters();
    payload.isDefinitiveSurveyOnly = this.checked;
    payload.ifsStartDepthDisabledRunIds = Array.from(this._internalUserCommonService.ifsStartDepthDisabledRunIds);
    payload.chartParameters = [];
    if (this.reportChartData.size > 0) {
      payload.chartParameters = Array.from(this.reportChartData.values());
    } else {
    }

    this._communicationService.getGenerateReportTemplates(payload, this.selectedTemplateId, this.wellListMap[this.selectedWellId])
      .pipe(takeUntil(this.destroy$))
      .subscribe(
        (response) => {
          loadingServiceHide('addwellbtn');
          let reportData = response.Data.ReportData;
          this.downloadWord(reportData);
        }, (err) => {
          this._internalUserCommonService.errorHandeling(err);
        }
      );
  };

  isGenerateReportDisabled(): boolean {
    return Array.from(this.reportChartData.values()).some(chartData => {
        if (chartData['IsChartSettingsOverride']) {
            const xMin = chartData['XAxisMin'];
            const xMax = chartData['XAxisMax'];
            const yMin = chartData['YAxisMin'];
            const yMax = chartData['YAxisMax'];
            if (
                xMin == null || xMax == null || yMin == null || yMax == null || 
                xMin >= xMax || 
                yMin >= yMax 
            ) {
                return true;
            }
        }
        return false; 
    });
  }

  selectImage(index: number) {
    document.getElementById('imageInput' + index)?.click();
  };

  handleImageChange(event: any, index: number) {
    const file = event.target.files[0];
    if (file) {
      // Validate that the file is an image
      if (!file.type.startsWith('image/')) {
        this._notification.error('Error', 'Please select an image file only. Videos and other file types are not supported.');
        // Clear the input
        event.target.value = '';
        return;
      }
      
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.imageUrls[index] = e.target.result;
        
        // Get the expected filename and extension from imageSettingsArr
        const imageSettings = this.imageSettingsArr[index];
        const expectedFileName = imageSettings?.FileName || 'image';
        const expectedExtension = imageSettings?.Extension || file.name.substring(file.name.lastIndexOf('.'));
        
        // Combine filename with extension
        const finalFileName = expectedFileName + expectedExtension;
        
        // Create a new File object with the correct filename
        const renamedFile = new File([file], finalFileName, { type: file.type });
        
        let data = new FormData();
        data.append("Upload", renamedFile);
        this._communicationService.generateReportImage(this.currentWellId, data, 'image')
          .pipe(takeUntil(this.destroy$))
          .subscribe(data => {
          }, (err) => {
            this._internalUserCommonService.errorHandeling(err);
          });
      };
      reader.readAsDataURL(file);
    }
  };

  downloadWord(data: any) {
    const mimeType = 'application/vnd.openxmlformats-officedocument.wordprocessingml.document';
    try {
      const blob = this.base64ToBlob(data.ReportData, mimeType);
      const sanitizedWellName = this.selectedWellId.replace(/[^a-z0-9]/gi, '_').toLowerCase();
      const fileName = `${sanitizedWellName}.docx`;
      this.downloadBlob(blob, fileName);
    } catch (error) {
      console.error("Failed to convert base64 to Blob:", error);
    }
  };

  base64ToBlob(base64: string, mime: string): Blob {
    try {
      const byteCharacters = atob(base64);
      const byteNumbers = new Array(byteCharacters.length);

      for (let i = 0; i < byteCharacters.length; i++) {
        byteNumbers[i] = byteCharacters.charCodeAt(i);
      }

      const byteArray = new Uint8Array(byteNumbers);
      return new Blob([byteArray], { type: mime });
    } catch (error) {
      throw new Error("The string to be decoded is not correctly encoded.");
    }
  };

  downloadBlob(blob: Blob, filename: string) {
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    window.URL.revokeObjectURL(url);
  }

  public onWellIdChanges(wellId: any): void {
    // Update currentWellId when well selection changes
    this.currentWellId = this.wellListMap[wellId];
    
    // Fetch images for the new well if template is already selected
    if (this.selectedTemplateId) {
      this.getImagesForTemplates();
    }
  }

  ngAfterViewInit(): void {
    setTimeout(() => {
      this.wellListData();
    }, 500);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
