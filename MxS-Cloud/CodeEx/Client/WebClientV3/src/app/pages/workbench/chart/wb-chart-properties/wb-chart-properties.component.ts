import { Component, Output, OnInit, OnDestroy, Input } from '@angular/core';
import { FormGroup, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { CommunicationService } from 'src/app/services/communication.service';
import { NzTabChangeEvent, NzTabsModule } from 'ng-zorro-antd/tabs';
import { MxSTickMark } from 'src/app/enums/MxsWorkBench';
import { ResetBtn } from 'src/app/models/Workbench/chart';
import { CommonModule } from '@angular/common';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzInputModule } from 'ng-zorro-antd/input';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { ColorPickerModule } from 'ngx-color-picker';
import { NzButtonModule } from 'ng-zorro-antd/button';

@Component({
  selector: 'app-wb-chart-properties',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzTabsModule, NzDividerModule, NzFormModule, NzSelectModule, NzCheckboxModule, NzInputNumberModule, NzInputModule,
    EnumKeyValueListPipe, NzToolTipModule, ColorPickerModule,NzButtonModule],
  templateUrl: './wb-chart-properties.component.html',
  styleUrls: ['./wb-chart-properties.component.less']
})

export class WbChartPropertiesComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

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
  public ngxPickerColor = "#884EA0"
  public yAxisMinValueChanged = false;
  public showXAxisResetBtn: ResetBtn = new ResetBtn();
  public showYAxisResetBtn: ResetBtn = new ResetBtn();


  @Input() xAxisMin: number | null = 0
  @Input() xAxisMax: number | null = 0
  @Input() yAxisMin: number | null = 0
  @Input() yAxisMax: number | null = 0
  @Input() selectedChartName: string = ''
  @Input() hasDisplaySeries: boolean = true

  constructor(public _communicationService: CommunicationService, private fb: UntypedFormBuilder) {}

  ngOnInit() {
    this.seriesForm = this.initSeriesForm();
    this.xAxisForm = this.initXAxisForm();
    this.yAxisForm = this.initYAxisForm();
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

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private onValueChange(form: FormGroup, axis: string) {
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

    const scaleBtns: string[] = ["step", "minimum", "maximum"];


    scaleBtns.forEach(btn => {
      if (form.get(btn)) {
        form.get(btn).valueChanges
          .pipe(takeUntil(this.destroy$))
          .subscribe((_) => {
          if (axis === 'xAxis') {
            this.showXAxisResetBtn[btn] = true;
          } else {
            this.showYAxisResetBtn[btn] = true;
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
      color: [{ value: '', disabled: true }],
      shape: [{ value: '', disabled: true }],
      style: [{ value: '', disabled: true }],
      size: [{ value: '', disabled: true }],
      weight: [{ value: '', disabled: true }]
    })
  }

  public initXAxisForm() {
    return this.fb.group({
      step: [null, { nonNullable: true }],
      showGridlines: [true, { nonNullable: true }],
      minimum: [parseFloat(this.xAxisMin.toFixed(2)), { nonNullable: true }],
      tickMark: [{ value: 0, disabled: false }, { nonNullable: true }],
      maximum: [parseFloat(this.xAxisMax.toFixed(2)), { nonNullable: true }],
      color: [{ value: "1", disabled: false }, { nonNullable: true }],
      decimals: [2, { nonNullable: true }],
      style: [{ value: "1", disabled: false }, { nonNullable: true }],
      weight: [{ value: "1", disabled: false }, { nonNullable: true }],
      interlaced: [false, { nonNullable: true }],
      interlacedColor: [{ value: '', disabled: true }, { nonNullable: true }]
    })
  }

  public initYAxisForm() {
    return this.fb.group({
      step: [null, { nonNullable: true }],
      showGridlines: [true, { nonNullable: true }],
      minimum: [parseFloat(this.yAxisMin.toFixed(10)), { nonNullable: true }],
      tickMark: [{ value: 0, disabled: false }, { nonNullable: true }],
      maximum: [parseFloat(this.yAxisMax.toFixed(10)), { nonNullable: true }],
      color: [{ value: "1", disabled: false }, { nonNullable: true }],
      decimals: [2, { nonNullable: true }],
      style: [{ value: "1", disabled: false }, { nonNullable: true }],
      weight: [{ value: "1", disabled: false }, { nonNullable: true }],
      interlaced: [false, { nonNullable: true }],
      interlacedColor: [{ value: '', disabled: true }, { nonNullable: true }]
    })
  }

  public onTabChange($event: NzTabChangeEvent) {
    this.currentTab = $event.index;
  }

  public handleResetButtonClick(btn: string, axis: string) {
    if (axis === 'xAxis') {
      this.xAxisForm.get(btn).reset();
      // Set flag AFTER reset() to prevent valueChanges from re-enabling it
      setTimeout(() => this.showXAxisResetBtn[btn] = false);
    } else {
      this.yAxisForm.get(btn).reset();
      setTimeout(() => this.showYAxisResetBtn[btn] = false);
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

  public onYAxisMinChange(): void {
    this.yAxisMinValueChanged = true;
  }

  getColorCode(variable: string, colorCode: string): void {
    this[variable] = colorCode;
  }

  onColorBtnClick(variable: string, event: any, open: boolean): void {
    event.stopPropagation();
    this[variable] = open;
  }

  onNgxChangeColor(variable: string, color: string): void {
    this[variable] = color;
  }

  onNgxPickerClick(event): void {
    event.stopPropagation();
  }

  public updateGridlinesState(): void {
    const gridlineControls = ['tickMark', 'weight', 'style', 'color'];
    const xShowGridlines = this.xAxisForm.get('showGridlines').value;
    gridlineControls.forEach(ctrl => {
      const c = this.xAxisForm.get(ctrl);
      if (c) { xShowGridlines ? c.enable({ emitEvent: false }) : c.disable({ emitEvent: false }); }
    });
    const yShowGridlines = this.yAxisForm.get('showGridlines').value;
    gridlineControls.forEach(ctrl => {
      const c = this.yAxisForm.get(ctrl);
      if (c) { yShowGridlines ? c.enable({ emitEvent: false }) : c.disable({ emitEvent: false }); }
    });
  }

  public updateInterlacedColorState(): void {
    const xInterlaced = this.xAxisForm.get("interlaced").value;
    const xInterlacedColor = this.xAxisForm.get("interlacedColor");
    if (xInterlaced) {
      xInterlacedColor.enable({ emitEvent: false });
    } else {
      xInterlacedColor.disable({ emitEvent: false });
    }
    const yInterlaced = this.yAxisForm.get("interlaced").value;
    const yInterlacedColor = this.yAxisForm.get("interlacedColor");
    if (yInterlaced) {
      yInterlacedColor.enable({ emitEvent: false });
    } else {
      yInterlacedColor.disable({ emitEvent: false });
    }
  }
}
