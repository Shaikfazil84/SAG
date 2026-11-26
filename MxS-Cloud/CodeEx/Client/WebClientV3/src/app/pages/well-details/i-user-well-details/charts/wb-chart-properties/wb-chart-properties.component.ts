import { Component, Output, OnInit, OnDestroy, Input, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup, FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { CommunicationService } from 'src/app/services/communication.service';
import { NzTabChangeEvent } from 'ng-zorro-antd/tabs';
import { MxSTickMark } from 'src/app/enums/MxsWorkBench';
import { ResetBtn } from 'src/app/models/Workbench/chart';
import { DefaultXAxisConfiguration } from 'src/app/models/Charts/DefaultXAxisConfiguration';
import { DefaultYAxisConfiguration } from 'src/app/models/Charts/DefaultYAxisConfiguration';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { DefaultThirdYAxisConfiguration } from 'src/app/models/Charts/Default3YAxisConfiguration';
import { DefaultSecondYAxisConfiguration } from 'src/app/models/Charts/Default2YAxisConfiguration';
import { DefaultFourthYAxisConfiguration } from 'src/app/models/Charts/Default4YAxisConfiguration';
import { CommonModule } from '@angular/common';
import { ColorPickerModule } from 'ngx-color-picker';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { NgZorroAntdModule } from 'src/app/shared-module/ng-zorro-antd.module';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';

@Component({
  selector: 'app-wb-chart-properties',
  standalone: true,
  imports: [NgZorroAntdModule,CommonModule,ReactiveFormsModule,FormsModule,EnumKeyValueListPipe,ColorPickerModule,AlphabeticalSortPipe],
  templateUrl: './wb-chart-properties.component.html',
  styleUrls: ['./wb-chart-properties.component.less']
})


export class WbChartPropertiesComponent implements OnInit, OnChanges, OnDestroy {
  private destroy$ = new Subject<void>();

  public seriesForm: UntypedFormGroup;
  public xAxisForm: UntypedFormGroup;
  public yAxisForm: UntypedFormGroup;
  public secondYAxisForm: UntypedFormGroup;
  public thirdYAxisForm: UntypedFormGroup;
  public fourthYAxisForm: UntypedFormGroup;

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
  public ngxPickerColor = "#884EA0"
  public yAxisMinValueChanged = false;
  public showXAxisResetBtn:ResetBtn = new ResetBtn();
  public showYAxisResetBtn:ResetBtn = new ResetBtn();
  public showSecondYAxisResetBtn:ResetBtn = new ResetBtn();
  public showThirdYAxisResetBtn:ResetBtn = new ResetBtn();
  public showFourthYAxisResetBtn:ResetBtn = new ResetBtn();

  // Store original default values for reset functionality
  private originalXAxisDefaults: any = {};
  private originalYAxisDefaults: any = {};
  private originalSecondYAxisDefaults: any = {};
  private originalThirdYAxisDefaults: any = {};
  private originalFourthYAxisDefaults: any = {};

  @Input() defaultXAxisConfiguration: DefaultXAxisConfiguration;
  @Input() defaultYAxisConfiguration: DefaultYAxisConfiguration;
  @Input() defaultSecondYAxisConfiguration: DefaultSecondYAxisConfiguration;
  @Input() defaultThirdYAxisConfiguration: DefaultThirdYAxisConfiguration;
  @Input() defaultFourthYAxisConfiguration: DefaultFourthYAxisConfiguration;
  @Input() yAxisTitle: string = '';
  @Input() y2AxisTitle: string = '';
  @Input() y3AxisTitle: string = '';
  @Input() y4AxisTitle: string = '';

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

  // @Input() xAxisMin: number | null = 0
  // @Input() xAxisMax: number | null = 0
  // @Input() yAxisMin: number | null = 0
  // @Input() yAxisMax: number | null = 0


  constructor(public _communicationService: CommunicationService, private fb: UntypedFormBuilder,private _internalCommonService: InternalUserCommonService) {
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['yAxisTitle'] || changes['y2AxisTitle'] || changes['y3AxisTitle'] || changes['y4AxisTitle']) {
      console.log('Y-Axis Titles received:', {
        yAxisTitle: this.yAxisTitle,
        y2AxisTitle: this.y2AxisTitle,
        y3AxisTitle: this.y3AxisTitle,
        y4AxisTitle: this.y4AxisTitle
      });
    }
  }

  ngOnInit() {
    if(this.defaultXAxisConfiguration){
    // this.seriesForm = this.initSeriesForm();
    this.xAxisForm = this.initXAxisForm();
    this.yAxisForm = this.initYAxisForm();

    // Store original default values for reset functionality
    this.originalXAxisDefaults = {
      step: this.defaultXAxisConfiguration.interval,
      minimum: this.defaultXAxisConfiguration.min,
      maximum: this.defaultXAxisConfiguration.max,
      showGridlines: this.defaultXAxisConfiguration.splitLine.show,
      tickMark: +(localStorage.getItem('xAxisTickMark') || 1),
      color: this.defaultXAxisConfiguration.splitLine.lineStyle.color,
      decimals: 2,
      style: this.defaultXAxisConfiguration.splitLine.lineStyle.type,
      weight: this.defaultXAxisConfiguration.splitLine.lineStyle.width,
      interlaced: this.defaultXAxisConfiguration.splitArea.show,
      interlacedColor: this.defaultXAxisConfiguration.splitArea.areaStyle.color[0]
    };

    this.originalYAxisDefaults = {
      step: this.defaultYAxisConfiguration.interval,
      minimum: this.defaultYAxisConfiguration.min,
      maximum: this.defaultYAxisConfiguration.max,
      showGridlines: this.defaultYAxisConfiguration.splitLine.show,
      tickMark: +(localStorage.getItem('yAxisTickMark') || 1),
      color: this.defaultYAxisConfiguration.splitLine.lineStyle.color,
      decimals: this.defaultYAxisConfiguration.decimalPlaces,
      style: this.defaultYAxisConfiguration.splitLine.lineStyle.type,
      weight: this.defaultYAxisConfiguration.splitLine.lineStyle.width,
      interlaced: this.defaultYAxisConfiguration.splitArea.show,
      interlacedColor: this.defaultYAxisConfiguration.splitArea.areaStyle.color[0]
    };

    // Initialize color code properties from configuration
    this.xAxisInterlacedColorCode = this.defaultXAxisConfiguration.splitArea.areaStyle.color[0];
    this.yAxisInterlacedColorCode = this.defaultYAxisConfiguration.splitArea.areaStyle.color[0];

    this._communicationService.getWBData("WBColors")
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: any) => {
        this.colors = data
      })
    this.currAttributes = this.svgAttributes.get("1") || {};
    this.currWidthAttributes = this.svgAttributes.get("1") || {};
    this.onValueChange(this.xAxisForm, "xAxis")
    this.onValueChange(this.yAxisForm, "yAxis")
    }

    if(this.defaultYAxisConfiguration && !this.yAxisForm){
      this.yAxisForm = this.initYAxisForm();
      this.originalYAxisDefaults = {
        step: this.defaultYAxisConfiguration.interval,
        minimum: this.defaultYAxisConfiguration.min,
        maximum: this.defaultYAxisConfiguration.max,
        showGridlines: this.defaultYAxisConfiguration.splitLine.show,
        tickMark: +(localStorage.getItem('yAxisTickMark') || 1),
        color: this.defaultYAxisConfiguration.splitLine.lineStyle.color,
        decimals: this.defaultYAxisConfiguration.decimalPlaces,
        style: this.defaultYAxisConfiguration.splitLine.lineStyle.type,
        weight: this.defaultYAxisConfiguration.splitLine.lineStyle.width,
        interlaced: this.defaultYAxisConfiguration.splitArea.show,
        interlacedColor: this.defaultYAxisConfiguration.splitArea.areaStyle.color[0]
      };
      this.onValueChange(this.yAxisForm, "yAxis")
    }

    if(this.defaultSecondYAxisConfiguration){
      this.secondYAxisForm = this.init2YAxisForm();
      this.originalSecondYAxisDefaults = {
        step: this.defaultSecondYAxisConfiguration.interval,
        minimum: this.defaultSecondYAxisConfiguration.min,
        maximum: this.defaultSecondYAxisConfiguration.max,
        showGridlines: this.defaultSecondYAxisConfiguration.splitLine.show,
        tickMark: 1,
        color: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.color,
        decimals: this.defaultSecondYAxisConfiguration.decimalPlaces,
        style: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.type,
        weight: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.width,
        interlaced: this.defaultSecondYAxisConfiguration.splitArea.show,
        interlacedColor: this.defaultSecondYAxisConfiguration.splitArea.areaStyle.color[0]
      };
      this.onValueChange(this.secondYAxisForm, "secondYAxis")
    }

    if(this.defaultThirdYAxisConfiguration){
      this.thirdYAxisForm = this.init3YAxisForm();
      this.originalThirdYAxisDefaults = {
        step: this.defaultThirdYAxisConfiguration.interval,
        minimum: this.defaultThirdYAxisConfiguration.min,
        maximum: this.defaultThirdYAxisConfiguration.max,
        showGridlines: this.defaultThirdYAxisConfiguration.splitLine.show,
        tickMark: 1,
        color: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.color,
        decimals: this.defaultThirdYAxisConfiguration.decimalPlaces,
        style: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.type,
        weight: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.width,
        interlaced: this.defaultThirdYAxisConfiguration.splitArea.show,
        interlacedColor: this.defaultThirdYAxisConfiguration.splitArea.areaStyle.color[0]
      };
      this.onValueChange(this.thirdYAxisForm, "thirdYAxis")
    }

    if(this.defaultFourthYAxisConfiguration){
      this.fourthYAxisForm = this.init4YAxisForm();
      this.originalFourthYAxisDefaults = {
        step: this.defaultFourthYAxisConfiguration.interval,
        minimum: this.defaultFourthYAxisConfiguration.min,
        maximum: this.defaultFourthYAxisConfiguration.max,
        showGridlines: this.defaultFourthYAxisConfiguration.splitLine.show,
        tickMark: 1,
        color: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.color,
        decimals: this.defaultFourthYAxisConfiguration.decimalPlaces,
        style: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.type,
        weight: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.width,
        interlaced: this.defaultFourthYAxisConfiguration.splitArea.show,
        interlacedColor: this.defaultFourthYAxisConfiguration.splitArea.areaStyle.color[0]
      };
      this.onValueChange(this.fourthYAxisForm, "fourthYAxis")
    }

    this.xAxisForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((values) => {
        this.updateDefaultXAxisConfiguration(values);
      });

    this.yAxisForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((values) => {
        this.updateDefaultYAxisConfiguration(values);
      });


    this.secondYAxisForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((values) => {
        this.updateDefaultSecondYAxisConfiguration(values);
      });

    
    this.thirdYAxisForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((values) => {
        this.updateDefaultThirdYAxisConfiguration(values);
      });

    this.fourthYAxisForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((values) => {
        this.updateDefaultFourthYAxisConfiguration(values);
      });

  }

  private onValueChange(form:FormGroup, axis:string){
    const controlsToDisable = ['tickMark', 'weight', 'style', 'color'];

    form.get('showGridlines').valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((showGridlines) => {
        controlsToDisable.forEach((controlName) => {
          const control = form.get(controlName);
          if (control) {
            showGridlines ? control.enable() : control.disable();
          }
        });
      });

    form.get("interlaced").valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((interlaced) => {
        if (!interlaced) {
          form.get("interlacedColor").disable();
        } else {
          form.get("interlacedColor").enable();
        }
      })

    const scaleBtns:string[] = ["step", "minimum", "maximum"];
    

    scaleBtns.forEach(btn => {
      if(form.get(btn)){
        form.get(btn).valueChanges
          .pipe(takeUntil(this.destroy$))
          .subscribe((value)=>{
          if(value !== null && value !== undefined && value !== '') {
            if(axis === 'xAxis'){
              this.showXAxisResetBtn[btn] = true;
            } else if(axis === 'yAxis'){
              this.showYAxisResetBtn[btn] = true;
            } else if(axis === 'secondYAxis'){
              this.showSecondYAxisResetBtn[btn] = true;
            } else if(axis === 'thirdYAxis'){
              this.showThirdYAxisResetBtn[btn] = true;
            } else if(axis === 'fourthYAxis'){
              this.showFourthYAxisResetBtn[btn] = true;
            }
          } else {
            // If value is cleared, show Auto button
            if(axis === 'xAxis'){
              this.showXAxisResetBtn[btn] = false;
            } else if(axis === 'yAxis'){
              this.showYAxisResetBtn[btn] = false;
            } else if(axis === 'secondYAxis'){
              this.showSecondYAxisResetBtn[btn] = false;
            } else if(axis === 'thirdYAxis'){
              this.showThirdYAxisResetBtn[btn] = false;
            } else if(axis === 'fourthYAxis'){
              this.showFourthYAxisResetBtn[btn] = false;
            }
          }
        })
      }
    })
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
    const interlacedEnabled = this.defaultXAxisConfiguration.splitArea.show;
    const interlacedColor = this.defaultXAxisConfiguration.splitArea.areaStyle.color[0];
    return this.fb.group({
      step: [this.defaultXAxisConfiguration.interval ?? null],
      showGridlines: [this.defaultXAxisConfiguration.splitLine.show, { nonNullable: true }],
      minimum: [typeof this.defaultXAxisConfiguration.min === 'number' ? parseFloat(this.defaultXAxisConfiguration.min.toFixed(2)) : null],
      maximum: [typeof this.defaultXAxisConfiguration.max === 'number' ? parseFloat(this.defaultXAxisConfiguration.max.toFixed(2)) : null],
      tickMark: [{ value: +(localStorage.getItem('xAxisTickMark') || 1), disabled: false }, { nonNullable: true }],
      color: [{ value: this.defaultXAxisConfiguration.splitLine.lineStyle.color, disabled: false }, { nonNullable: true }],
      decimals: [2, { nonNullable: true }],
      style: [{ value: this.defaultXAxisConfiguration.splitLine.lineStyle.type, disabled: false }, { nonNullable: true }],
      weight: [{ value: this.defaultXAxisConfiguration.splitLine.lineStyle.width, disabled: false }, { nonNullable: true }],
      interlaced: [interlacedEnabled, { nonNullable: true }],
      interlacedColor: [{ value: interlacedColor, disabled: !interlacedEnabled }, { nonNullable: true }]
    })
  }

  public initYAxisForm() {
    const interlacedEnabled = this.defaultYAxisConfiguration.splitArea.show;
    const interlacedColor = this.defaultYAxisConfiguration.splitArea.areaStyle.color[0];
    return this.fb.group({
      step: [this.defaultYAxisConfiguration.interval ?? null],
      showGridlines: [this.defaultYAxisConfiguration.splitLine.show, { nonNullable: true }],
      minimum: [typeof this.defaultYAxisConfiguration.min === 'number' ? parseFloat(this.defaultYAxisConfiguration.min.toFixed(2)) : null],
      maximum: [typeof this.defaultYAxisConfiguration.max === 'number' ? parseFloat(this.defaultYAxisConfiguration.max.toFixed(2)) : null],
      tickMark: [{ value: +(localStorage.getItem('yAxisTickMark') || 1), disabled: false }, { nonNullable: true }],
      color: [{ value: this.defaultYAxisConfiguration.splitLine.lineStyle.color, disabled: false }, { nonNullable: true }],
      decimals: [this.defaultYAxisConfiguration.decimalPlaces, { nonNullable: true }],
      style: [{ value: this.defaultYAxisConfiguration.splitLine.lineStyle.type, disabled: false }, { nonNullable: true }],
      weight: [{ value: this.defaultYAxisConfiguration.splitLine.lineStyle.width, disabled: false }, { nonNullable: true }],
      interlaced: [interlacedEnabled, { nonNullable: true }],
      interlacedColor: [{ value: interlacedColor, disabled: !interlacedEnabled }, { nonNullable: true }]
    })
  }

  public init2YAxisForm() {
    const interlacedEnabled = this.defaultSecondYAxisConfiguration.splitArea.show;
    const interlacedColor = this.defaultSecondYAxisConfiguration.splitArea.areaStyle.color[0];
    return this.fb.group({
      step: [this.defaultSecondYAxisConfiguration.interval, { nonNullable: true }],
      showGridlines: [this.defaultSecondYAxisConfiguration.splitLine.show, { nonNullable: true }],
      minimum: [parseFloat(this.defaultSecondYAxisConfiguration.min.toFixed(2)), { nonNullable: true }],
      maximum: [parseFloat(this.defaultSecondYAxisConfiguration.max.toFixed(2)), { nonNullable: true }],
      tickMark: [{ value: 1, disabled: false }, { nonNullable: true }],
      color: [{ value: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.color, disabled: false }, { nonNullable: true }],
      decimals: [this.defaultSecondYAxisConfiguration.decimalPlaces, { nonNullable: true }],
      style: [{ value: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.type, disabled: false }, { nonNullable: true }],
      weight: [{ value: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.width, disabled: false }, { nonNullable: true }],
      interlaced: [interlacedEnabled, { nonNullable: true }],
      interlacedColor: [{ value: interlacedColor, disabled: !interlacedEnabled }, { nonNullable: true }]
    })
  }

  public init3YAxisForm() {
    const interlacedEnabled = this.defaultThirdYAxisConfiguration.splitArea.show;
    const interlacedColor = this.defaultThirdYAxisConfiguration.splitArea.areaStyle.color[0];
    return this.fb.group({
      step: [this.defaultThirdYAxisConfiguration.interval, { nonNullable: true }],
      showGridlines: [this.defaultThirdYAxisConfiguration.splitLine.show, { nonNullable: true }],
      minimum: [parseFloat(this.defaultThirdYAxisConfiguration.min.toFixed(2)), { nonNullable: true }],
      maximum: [parseFloat(this.defaultThirdYAxisConfiguration.max.toFixed(2)), { nonNullable: true }],
      tickMark: [{ value: 1, disabled: false }, { nonNullable: true }],
      color: [{ value: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.color, disabled: false }, { nonNullable: true }],
      decimals: [this.defaultThirdYAxisConfiguration.decimalPlaces, { nonNullable: true }],
      style: [{ value: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.type, disabled: false }, { nonNullable: true }],
      weight: [{ value: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.width, disabled: false }, { nonNullable: true }],
      interlaced: [interlacedEnabled, { nonNullable: true }],
      interlacedColor: [{ value: interlacedColor, disabled: !interlacedEnabled }, { nonNullable: true }]
    })
  }

  public init4YAxisForm() {
    const interlacedEnabled = this.defaultFourthYAxisConfiguration.splitArea.show;
    const interlacedColor = this.defaultFourthYAxisConfiguration.splitArea.areaStyle.color[0];
    return this.fb.group({
      step: [this.defaultFourthYAxisConfiguration.interval, { nonNullable: true }],
      showGridlines: [this.defaultFourthYAxisConfiguration.splitLine.show, { nonNullable: true }],
      minimum: [parseFloat(this.defaultFourthYAxisConfiguration.min.toFixed(2)), { nonNullable: true }],
      maximum: [parseFloat(this.defaultFourthYAxisConfiguration.max.toFixed(2)), { nonNullable: true }],
      tickMark: [{ value: 1, disabled: false }, { nonNullable: true }],
      color: [{ value: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.color, disabled: false }, { nonNullable: true }],
      decimals: [this.defaultFourthYAxisConfiguration.decimalPlaces, { nonNullable: true }],
      style: [{ value: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.type, disabled: false }, { nonNullable: true }],
      weight: [{ value: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.width, disabled: false }, { nonNullable: true }],
      interlaced: [interlacedEnabled, { nonNullable: true }],
      interlacedColor: [{ value: interlacedColor, disabled: !interlacedEnabled }, { nonNullable: true }]
    })
  }


  public onTabChange($event: NzTabChangeEvent) {
    this.currentTab = $event.index;
  }

  public handleResetButtonClick(btn:string, axis:string){
    if(axis === 'xAxis'){
      this.showXAxisResetBtn[btn] = false;
      this.xAxisForm.get(btn).setValue(this.originalXAxisDefaults[btn], { emitEvent: false });
    } else if(axis === 'yAxis'){
      this.showYAxisResetBtn[btn] = false;
      this.yAxisForm.get(btn).setValue(this.originalYAxisDefaults[btn], { emitEvent: false });
    } else if(axis === 'secondYAxis'){
      this.showSecondYAxisResetBtn[btn] = false;
      this.secondYAxisForm.get(btn).setValue(this.originalSecondYAxisDefaults[btn], { emitEvent: false });
    } else if(axis === 'thirdYAxis'){
      this.showThirdYAxisResetBtn[btn] = false;
      this.thirdYAxisForm.get(btn).setValue(this.originalThirdYAxisDefaults[btn], { emitEvent: false });
    } else if(axis === 'fourthYAxis'){
      this.showFourthYAxisResetBtn[btn] = false;
      this.fourthYAxisForm.get(btn).setValue(this.originalFourthYAxisDefaults[btn], { emitEvent: false });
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
    
    // Determine which form and control to update based on the variable
    if (variable === 'xAxisColorCode') {
      this.xAxisForm.controls['color'].setValue(colorCode);
    } else if (variable === 'xAxisInterlacedColorCode') {
      this.xAxisForm.controls['interlacedColor'].setValue(colorCode);
    } else if (variable === 'yAxisColorCode') {
      this.yAxisForm.controls['color'].setValue(colorCode);
    } else if (variable === 'yAxisInterlacedColorCode') {
      this.yAxisForm.controls['interlacedColor'].setValue(colorCode);
    }
  }

  onColorBtnClick(variable:string, event: any, open: boolean): void {
    event.stopPropagation();
    this[variable] = open;
  }
  


  onNgxChangeColor(variable: string, color: string): void {
    this[variable] = color;
    
    // Determine which form and control to update based on the variable
    if (variable === 'xAxisColorCode') {
      this.xAxisForm.controls['color'].setValue(color);
    } else if (variable === 'xAxisInterlacedColorCode') {
      this.xAxisForm.controls['interlacedColor'].setValue(color);
    } else if (variable === 'yAxisColorCode') {
      this.yAxisForm.controls['color'].setValue(color);
    } else if (variable === 'yAxisInterlacedColorCode') {
      this.yAxisForm.controls['interlacedColor'].setValue(color);
    }
  }

  onNgxPickerClick(event): void {
    event.stopPropagation();
  }


  private updateDefaultXAxisConfiguration(values: any) {
    localStorage.setItem('xAxisTickMark', values.tickMark);
    
    // Sync the color code property
    if (values.interlacedColor) {
      this.xAxisInterlacedColorCode = values.interlacedColor;
    }
    
    // Format interlaced color - need array with alternating colors for ECharts splitArea
    const interlacedColors = values.interlacedColor 
      ? [values.interlacedColor, 'transparent'] 
      : ['rgba(200, 200, 200, 0.3)', 'transparent'];
    
    this.defaultXAxisConfiguration = {
      ...this.defaultXAxisConfiguration,
      min: values.minimum,
      max: values.maximum,
      interval: values.step,
      splitLine: {
        ...this.defaultXAxisConfiguration.splitLine,
        show: values.showGridlines,
        lineStyle: {
          ...this.defaultXAxisConfiguration.splitLine.lineStyle,
          color: values.color,
          type: values.style,
          width : Number(values.weight)
        },
        
      },
      splitArea: {
        ...this.defaultXAxisConfiguration.splitArea,
        show: values.interlaced,
        areaStyle: {
          color: interlacedColors
        }
      },
      
      // update other properties based on form values
    };

    this._internalCommonService.xAxisSettingsData.emit(this.defaultXAxisConfiguration);
  }
  
  private updateDefaultYAxisConfiguration(values: any) {
    localStorage.setItem('yAxisTickMark', values.tickMark);
    
    // Sync the color code property
    if (values.interlacedColor) {
      this.yAxisInterlacedColorCode = values.interlacedColor;
    }
    
    // Format interlaced color - need array with alternating colors for ECharts splitArea
    const interlacedColors = values.interlacedColor 
      ? [values.interlacedColor, 'transparent'] 
      : ['rgba(200, 200, 200, 0.3)', 'transparent'];
    
    this.defaultYAxisConfiguration = {
      ...this.defaultYAxisConfiguration,
      min: values.minimum,
      max: values.maximum,
      interval: values.step,
      decimalPlaces : values.decimals,
      splitLine: {
        ...this.defaultYAxisConfiguration.splitLine,
        show: values.showGridlines,
        lineStyle: {
          ...this.defaultYAxisConfiguration.splitLine.lineStyle,
          color: values.color,
          type: values.style,
          width : Number(values.weight)
        }
      },
      splitArea: {
        ...this.defaultYAxisConfiguration.splitArea,
        show: values.interlaced,
        areaStyle: {
          color: interlacedColors
        }
      },
      
      // update other properties based on form values
    };

    this._internalCommonService.yAxisSettingsData.emit(this.defaultYAxisConfiguration);
  }
  

  private updateDefaultSecondYAxisConfiguration(values: any) {
    // Format interlaced color - need array with alternating colors for ECharts splitArea
    const interlacedColors = values.interlacedColor 
      ? [values.interlacedColor, 'transparent'] 
      : ['rgba(200, 200, 200, 0.3)', 'transparent'];
      
    this.defaultSecondYAxisConfiguration = {
      ...this.defaultSecondYAxisConfiguration,
      min: values.minimum,
      max: values.maximum,
      decimalPlaces : values.decimals,
      interval: values.step,
      splitLine: {
        ...this.defaultSecondYAxisConfiguration.splitLine,
        show: values.showGridlines,
        lineStyle: {
          ...this.defaultSecondYAxisConfiguration.splitLine.lineStyle,
          color: values.color,
          type: values.style,
          width : Number(values.weight)
        }
      },
      splitArea: {
        ...this.defaultSecondYAxisConfiguration.splitArea,
        show: values.interlaced,
        areaStyle: {
          color: interlacedColors
        }
      },
      
      // update other properties based on form values
    };

    this._internalCommonService.secondYAxisSettingsData.emit(this.defaultSecondYAxisConfiguration);
  }

  
  private updateDefaultThirdYAxisConfiguration(values: any) {
    // Format interlaced color - need array with alternating colors for ECharts splitArea
    const interlacedColors = values.interlacedColor 
      ? [values.interlacedColor, 'transparent'] 
      : ['rgba(200, 200, 200, 0.3)', 'transparent'];
      
    this.defaultThirdYAxisConfiguration = {
      ...this.defaultThirdYAxisConfiguration,
      min: values.minimum,
      max: values.maximum,
      decimalPlaces : values.decimals,
      interval: values.step,
      splitLine: {
        ...this.defaultThirdYAxisConfiguration.splitLine,
        show: values.showGridlines,
        lineStyle: {
          ...this.defaultThirdYAxisConfiguration.splitLine.lineStyle,
          color: values.color,
          type: values.style,
          width : Number(values.weight)
        }
      },
      splitArea: {
        ...this.defaultThirdYAxisConfiguration.splitArea,
        show: values.interlaced,
        areaStyle: {
          color: interlacedColors
        }
      },
      
      // update other properties based on form values
    };

    this._internalCommonService.thirdYAxisSettingsData.emit(this.defaultThirdYAxisConfiguration);
  }

  private updateDefaultFourthYAxisConfiguration(values: any) {
    // Format interlaced color - need array with alternating colors for ECharts splitArea
    const interlacedColors = values.interlacedColor 
      ? [values.interlacedColor, 'transparent'] 
      : ['rgba(200, 200, 200, 0.3)', 'transparent'];
      
    this.defaultFourthYAxisConfiguration = {
      ...this.defaultFourthYAxisConfiguration,
      min: values.minimum,
      max: values.maximum,
      decimalPlaces : values.decimals,
      interval: values.step,
      splitLine: {
        ...this.defaultFourthYAxisConfiguration.splitLine,
        show: values.showGridlines,
        lineStyle: {
          ...this.defaultFourthYAxisConfiguration.splitLine.lineStyle,
          color: values.color,
          type: values.style,
          width : Number(values.weight)
        }
      },
      splitArea: {
        ...this.defaultFourthYAxisConfiguration.splitArea,
        show: values.interlaced,
        areaStyle: {
          color: interlacedColors
        }
      },
      
      // update other properties based on form values
    };

    this._internalCommonService.fourthYAxisSettingsData.emit(this.defaultFourthYAxisConfiguration);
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
    
    if (formName === this.xAxisForm) {
      this.xAxisForm.patchValue(this.originalXAxisDefaults, { emitEvent: false });
      this.showXAxisResetBtn = new ResetBtn();
    } else if (formName === this.yAxisForm) {
      this.yAxisForm.patchValue(this.originalYAxisDefaults, { emitEvent: false });
      
      this.showYAxisResetBtn = new ResetBtn();
    } else if (formName === this.secondYAxisForm) {
      this.secondYAxisForm.patchValue(this.originalSecondYAxisDefaults, { emitEvent: false });
      
      this.showSecondYAxisResetBtn = new ResetBtn();
    } else if (formName === this.thirdYAxisForm) {
      this.thirdYAxisForm.patchValue(this.originalThirdYAxisDefaults, { emitEvent: false });
      
      this.showThirdYAxisResetBtn = new ResetBtn();
    } else if (formName === this.fourthYAxisForm) {
      this.fourthYAxisForm.patchValue(this.originalFourthYAxisDefaults, { emitEvent: false });
      
      this.showFourthYAxisResetBtn = new ResetBtn();
    }

  }
  
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

}

