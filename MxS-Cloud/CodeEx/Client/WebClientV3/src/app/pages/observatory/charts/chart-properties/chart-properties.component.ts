import { CommonModule } from '@angular/common';
import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { ReactiveFormsModule, FormsModule, UntypedFormGroup, UntypedFormBuilder, FormGroup } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzColorPickerModule } from 'ng-zorro-antd/color-picker';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTabChangeEvent, NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { MxSTickMark } from 'src/app/enums/MxsWorkBench';
import { ChartAxisScale } from 'src/app/models/Charts/ChartAxisScale';
import { DefaultXAxisConfiguration } from 'src/app/models/Charts/DefaultXAxisConfiguration';
import { ResetBtn } from 'src/app/models/Workbench/chart';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

@Component({
  selector: 'app-chart-properties',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,FormsModule,EnumKeyValueListPipe,NzTabsModule,NzFormModule,NzDividerModule,NzInputModule,
    NzCheckboxModule,NzSelectModule,NzInputNumberModule,NzToolTipModule,NzButtonModule,NzColorPickerModule,NzDatePickerModule ],
  templateUrl: './chart-properties.component.html',
  styleUrl: './chart-properties.component.less'
})
export class ChartPropertiesComponent implements OnChanges {
  public seriesForm: UntypedFormGroup;
  public xAxisForm: UntypedFormGroup;
  public yAxisForm: UntypedFormGroup;

  public currentTab: number = 0;
  public xAxisColorCode: string = "#808080";
  public yAxisColorCode: string = "#808080";
  public xAxisInterlacedColorCode: string = "#808080";
  public yAxisInterlacedColorCode: string = "#808080";
  public currAttributes: any;
  public currWidthAttributes: any;
  public colors: [{ name: string, hexCode: string; }];
  public isAdvanced: boolean = false;
  public xIsInterlacedAdvanced: boolean = false;
  public yIsInterlacedAdvanced: boolean = false;
  public mxSTickMark = MxSTickMark;
  public yAxisMinValueChanged = false;
  public showXAxisResetBtn:ResetBtn = new ResetBtn();
  public showYAxisResetBtn:ResetBtn = new ResetBtn();

  @Input() defaultXAxisConfiguration: DefaultXAxisConfiguration;
  @Input() ChartYAxisScale1: ChartAxisScale;
  @Input() yAxisTitle: string;

  public defaultXYAxisFormStyle: any = [
    {
      name: 'Solid',
      value: 'solid'
    },
    {
      name: 'Dashed',
      value: 'dashed'
    },
    {
      name: 'Dotted',
      value: 'dotted'
    }
  ]

  constructor(public _communicationService: CommunicationService, private fb: UntypedFormBuilder,private _internalCommonService: InternalUserCommonService) {
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['defaultXAxisConfiguration'] && !changes['defaultXAxisConfiguration'].firstChange && this.xAxisForm && this.defaultXAxisConfiguration) {
      if (this.xAxisForm.dirty) return;
      const minValue = this.defaultXAxisConfiguration.min instanceof Date ? this.defaultXAxisConfiguration.min : (isNaN(this.defaultXAxisConfiguration.min as number) ? null : this.defaultXAxisConfiguration.min);
      const maxValue = this.defaultXAxisConfiguration.max instanceof Date ? this.defaultXAxisConfiguration.max : (isNaN(this.defaultXAxisConfiguration.max as number) ? null : this.defaultXAxisConfiguration.max);
      this.xAxisForm.patchValue({ step: this.defaultXAxisConfiguration.interval, minimum: minValue, maximum: maxValue, decimals: this.defaultXAxisConfiguration.decimals || 2, showGridlines: this.defaultXAxisConfiguration.splitLine.show, tickMark: this.defaultXAxisConfiguration.tickMark || 1, color: this.defaultXAxisConfiguration.splitLine.lineStyle.color, style: this.defaultXAxisConfiguration.splitLine.lineStyle.type, weight: this.defaultXAxisConfiguration.splitLine.lineStyle.width, interlaced: this.defaultXAxisConfiguration.interlaced || false, interlacedColor: this.defaultXAxisConfiguration.interlacedColor || '#808080' }, { emitEvent: false });
    }
  }

  ngOnInit() {

   

    if(this.defaultXAxisConfiguration){
    // this.seriesForm = this.initSeriesForm();
    this.xAxisForm = this.initXAxisForm();
    this.yAxisForm = this.initYAxisForm();

    this._communicationService.getWBData("WBColors").subscribe((data: any) => {
      this.colors = data
    })
    this.currAttributes = this.svgAttributes.get("1") || {};
    this.currWidthAttributes = this.svgAttributes.get("1") || {};
    this.onValueChange(this.xAxisForm, "xAxis");
    this.setInitialDisabledState(this.xAxisForm);
    }

    if(this.ChartYAxisScale1){
      this.yAxisForm = this.initYAxisForm();
      this.onValueChange(this.yAxisForm, "yAxis");
      this.setInitialDisabledState(this.yAxisForm);
    }




  }

  private onValueChange(form:FormGroup, axis:string){
    const controlsToDisable = ['tickMark', 'weight', 'style', 'color'];

    form.get('showGridlines').valueChanges.subscribe((showGridlines) => {
      controlsToDisable.forEach((controlName) => {
        const control = form.get(controlName);
        if (control) {
          if (showGridlines) {
            control.enable({ emitEvent: false });
          } else {
            control.disable({ emitEvent: false });
          }
        }
      });
    });

    form.get("interlaced").valueChanges.subscribe((interlaced) => {
      if (!interlaced) {
        form.get("interlacedColor").disable({ emitEvent: false });
      } else {
        form.get("interlacedColor").enable({ emitEvent: false });
      }
    })

    const scaleBtns:string[] = ["step", "minimum", "maximum"];
    

    scaleBtns.forEach(btn => {
      if(form.get(btn)){
        form.get(btn).valueChanges.subscribe((_)=>{
          if(axis === 'xAxis'){
            this.showXAxisResetBtn[btn] = true;
          } else {
            this.showYAxisResetBtn[btn] = true;
          }
        })
      }
    })
  }

  private setInitialDisabledState(form: FormGroup) {
    const controlsToDisable = ['tickMark', 'weight', 'style', 'color'];
    const showGridlines = form.get('showGridlines')?.value;
    controlsToDisable.forEach((controlName) => {
      const control = form.get(controlName);
      if (control) {
        if (showGridlines) { control.enable({ emitEvent: false }); } else { control.disable({ emitEvent: false }); }
      }
    });
    const interlaced = form.get('interlaced')?.value;
    const interlacedColorControl = form.get('interlacedColor');
    if (interlacedColorControl) {
      if (interlaced) { interlacedColorControl.enable({ emitEvent: false }); } else { interlacedColorControl.disable({ emitEvent: false }); }
    }
  }

  svgAttributes = new Map<string, any>([
    ['1', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '', strokeWidth: 0.1, strokeColor: '#9999ff' }],
    ['2', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '4', strokeWidth: 0.5, strokeColor: '#ff9999' }],
    ['3', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '1 1', strokeWidth: 0.5, strokeColor: '#ff9999' }],
    ['4', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '2 1', strokeWidth: 1, strokeColor: '#ff9999' }],
    ['5', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '2 1 1', strokeWidth: 2, strokeColor: '#ff9999' }],
  ]);

  public initSeriesForm() {
    return this.fb.group({
      pointLabels: false,
      showPumpStatus: false,
      color: [{value: '', disabled: true}],
      shape: [{ value: '', disabled: true }],
      style: [{ value: '', disabled: true }],
      size: [{ value: '', disabled: true }],
      weight: [{ value: '', disabled: true }]
    })
  }

  public initXAxisForm() {
    const interlacedEnabled = this.defaultXAxisConfiguration.interlaced || false;
    const interlacedColor = this.defaultXAxisConfiguration.interlacedColor || '#808080';
    return this.fb.group({
      step: [this.defaultXAxisConfiguration.interval, { nonNullable: true }],
      showGridlines: [this.defaultXAxisConfiguration.splitLine.show, { nonNullable: true }],
      minimum: [this.defaultXAxisConfiguration.min, { nonNullable: true }],
      maximum: [this.defaultXAxisConfiguration.max, { nonNullable: true }],
      tickMark: [this.defaultXAxisConfiguration.tickMark || 1, { nonNullable: true }],
      color: [this.defaultXAxisConfiguration.splitLine.lineStyle.color, { nonNullable: true }],
      decimals: [this.defaultXAxisConfiguration.decimals || 2, { nonNullable: true }],
      style: [this.defaultXAxisConfiguration.splitLine.lineStyle.type, { nonNullable: true }],
      weight: [this.defaultXAxisConfiguration.splitLine.lineStyle.width, { nonNullable: true }],
      interlaced: [interlacedEnabled, { nonNullable: true }],
      interlacedColor: [{ value: interlacedColor, disabled: !interlacedEnabled }, { nonNullable: true }]
    })
  }

  public initYAxisForm() {
    const minValue = isNaN(this.ChartYAxisScale1.defaultMin) ? null : parseFloat(this.ChartYAxisScale1.defaultMin.toFixed(2));
    const maxValue = isNaN(this.ChartYAxisScale1.defaultMax) ? null : parseFloat(this.ChartYAxisScale1.defaultMax.toFixed(2));
    const interlacedEnabled = this.ChartYAxisScale1.interlaced || false;
    const interlacedColor = this.ChartYAxisScale1.interlacedColor || '#808080';
    return this.fb.group({
      step: [this.ChartYAxisScale1.defaultStep, { nonNullable: true }],
      showGridlines: [this.ChartYAxisScale1.splitLine.show, { nonNullable: true }],
      minimum: [minValue, { nonNullable: true }],
      maximum: [maxValue, { nonNullable: true }],
      tickMark: [this.ChartYAxisScale1.tickMark || 1, { nonNullable: true }],
      color: [this.ChartYAxisScale1.splitLine.lineStyle.color, { nonNullable: true }],
      decimals: [this.ChartYAxisScale1.decimalPlaces || 2, { nonNullable: true }],
      style: [this.ChartYAxisScale1.splitLine.lineStyle.type, { nonNullable: true }],
      weight: [this.ChartYAxisScale1.splitLine.lineStyle.width, { nonNullable: true }],
      interlaced: [interlacedEnabled, { nonNullable: true }],
      interlacedColor: [{ value: interlacedColor, disabled: !interlacedEnabled }, { nonNullable: true }]
    })
  }


  public onTabChange($event: NzTabChangeEvent) {
    this.currentTab = $event.index;
  }

  public handleResetButtonClick(btn:string, axis:string){
    if(axis === 'xAxis'){
      this.showXAxisResetBtn[btn] = false
      this.xAxisForm.get(btn).reset();
    } else {
      this.showYAxisResetBtn[btn] = false
      this.yAxisForm.get(btn).reset();
    }
  }

  setSelectedColor(color: string) {
    this.xAxisColorCode = color;
  }

  onStyleChange($event): void {
    this.currAttributes = this.svgAttributes.get($event) || {};
  }

  onWidthChange($event): void {
    this.currWidthAttributes = this.svgAttributes.get($event) || {};
  }

  public onYAxisMinChange():void{
    this.yAxisMinValueChanged = true;
  }

  getColorCode(variable:string, colorCode: string): void {
    this[variable] = colorCode;
    this.xAxisForm.controls['color'].setValue(colorCode)

  }

  onColorBtnClick(variable:string, event: any, open: boolean): void {
    event.stopPropagation();
    this[variable] = open;
  }
  


  onNgxChangeColor(variable: string, color: string): void {
    this[variable] = color;
    this.xAxisForm.controls['colors'].setValue(color)
  }

  onNgxPickerClick(event): void {
    event.stopPropagation();
  }

  public applyXAxisChanges() {
    const values = this.xAxisForm.value;
    this.updateDefaultXAxisConfiguration(values);
  }

  public applyYAxisChanges() {
    const values = this.yAxisForm.value;
    this.updateDefaultYAxisConfiguration(values);
  }

  private updateDefaultXAxisConfiguration(values: any) {
    const minValue = values.minimum instanceof Date ? values.minimum : values.minimum;
    const maxValue = values.maximum instanceof Date ? values.maximum : values.maximum;
    const interval = values.step ? Number(values.step) : null;
    Object.assign(this.defaultXAxisConfiguration, {
      min: minValue,
      max: maxValue,
      interval: interval,
      decimals: values.decimals || 2,
      tickMark: values.tickMark || 1,
      interlaced: values.interlaced || false,
      interlacedColor: values.interlacedColor || '#808080',
      splitLine: {
        ...this.defaultXAxisConfiguration.splitLine,
        show: values.showGridlines,
        lineStyle: {
          ...this.defaultXAxisConfiguration.splitLine.lineStyle,
          color: values.color,
          type: values.style,
          width : Number(values.weight)
        }
      },
      splitArea: {
        show: values.interlaced || false,
        areaStyle: {
          color: [values.interlacedColor || '#808080', 'transparent']
        }
      }
    });

    this._internalCommonService.xAxisObChartsSettingsData.emit(this.defaultXAxisConfiguration);
  }
  
  private updateDefaultYAxisConfiguration(values: any) {
    Object.assign(this.ChartYAxisScale1, {
      defaultMin: values.minimum,
      defaultMax: values.maximum,
      defaultStep: values.step ? Number(values.step) : null,
      decimalPlaces : values.decimals,
      tickMark: values.tickMark,
      interlaced: values.interlaced || false,
      interlacedColor: values.interlacedColor || '#808080',
      splitLine: {
        ...this.ChartYAxisScale1.splitLine,
        show: values.showGridlines,
        lineStyle: {
          ...this.ChartYAxisScale1.splitLine.lineStyle,
          color: values.color,
          type: values.style,
          width : Number(values.weight)
        }
      },
      splitArea: {
        show: values.interlaced || false,
        areaStyle: {
          color: [values.interlacedColor || '#808080', 'transparent']
        }
      }
    });

    this._internalCommonService.yAxisSettingsData.emit(this.ChartYAxisScale1);
  }
  

  checkIfNaN(value: any): boolean {
    if(isNaN(value)){
      return false
    }
    else{
      return true
    }
  }

  resetForm(e: MouseEvent, formName: any): void {
    e.preventDefault();
    return formName.reset();

  }
  
}
