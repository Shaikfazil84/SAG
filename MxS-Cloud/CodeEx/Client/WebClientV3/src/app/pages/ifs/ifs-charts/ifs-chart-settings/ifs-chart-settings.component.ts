import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzColorPickerModule } from 'ng-zorro-antd/color-picker';

export interface IfsAxisConfig {
  min: number | null;
  max: number | null;
  interval: number | null;
  decimals: number;
  showGridlines: boolean;
  gridlineColor: string;
  gridlineStyle: string;
  gridlineWeight: number;
}

@Component({
  selector: 'app-ifs-chart-settings',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTabsModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    NzSelectModule,
    NzCheckboxModule,
    NzDividerModule,
    NzGridModule,
    NzButtonModule,
    NzColorPickerModule
  ],
  templateUrl: './ifs-chart-settings.component.html',
  styleUrl: './ifs-chart-settings.component.less'
})
export class IfsChartSettingsComponent implements OnInit {
  @Input() xAxisConfig: IfsAxisConfig = this.getDefaultAxisConfig();
  @Input() yAxisConfig: IfsAxisConfig = this.getDefaultAxisConfig();
  @Input() y2AxisConfig: IfsAxisConfig | null = null;
  @Input() xAxisTitle: string = 'X Axis';
  @Input() yAxisTitle: string = 'Y Axis';
  @Input() y2AxisTitle: string = 'Y2 Axis';

  @Output() configChanged = new EventEmitter<{ xAxis: IfsAxisConfig; yAxis: IfsAxisConfig; y2Axis: IfsAxisConfig | null }>();

  gridlineStyles = [
    { label: 'Solid', value: 'solid' },
    { label: 'Dashed', value: 'dashed' },
    { label: 'Dotted', value: 'dotted' }
  ];

  ngOnInit(): void {}

  getDefaultAxisConfig(): IfsAxisConfig {
    return {
      min: null,
      max: null,
      interval: null,
      decimals: 2,
      showGridlines: true,
      gridlineColor: '#808080',
      gridlineStyle: 'solid',
      gridlineWeight: 0.5
    };
  }

  resetXAxis(): void {
    Object.assign(this.xAxisConfig, this.getDefaultAxisConfig());
  }

  resetYAxis(): void {
    Object.assign(this.yAxisConfig, this.getDefaultAxisConfig());
  }

  resetY2Axis(): void {
    if (this.y2AxisConfig) {
      Object.assign(this.y2AxisConfig, this.getDefaultAxisConfig());
    }
  }

  emitChanges(): void {
    this.configChanged.emit({
      xAxis: { ...this.xAxisConfig },
      yAxis: { ...this.yAxisConfig },
      y2Axis: this.y2AxisConfig ? { ...this.y2AxisConfig } : null
    });
  }
}
