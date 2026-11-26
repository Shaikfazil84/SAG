import { MxSChartAxisType } from "src/app/enums/MxSChartAxisType";
import { MxSUnitSystemEnum } from "src/app/enums/MxSUnitSystemEnum";

export class ChartAxisConfiguration {
    isDateTime: boolean;
    axisType: MxSChartAxisType;
    useFixedBoundaryValue: boolean;
    currentUnitSystem: MxSUnitSystemEnum;
    axisName: string;
    axisTitle: string;
    visible: boolean;
    step: number;
    min: number;
    max: number;
    fixMin: number = NaN;
    fixMax: number = NaN;
    decimals: number;
    unitLabel: string;
    alignAnnoTemplate: boolean;
    annoFormat: string;
    calculatePhase: boolean;
    showGridlines: boolean;
    ignoreUnit: boolean;
    tickmark: '';
    gridlineColor: string; // Assuming you have a string representation of color
    gridlineStrokeDashArray: number[];
    gridlineStrokeThickness: number;
    interlaced: boolean;
    interlacedColor: string; // Assuming you have a string representation of color
    logarithmic: boolean;
    angle: '';
    category: '';
  }

  export class AxisConfigurations
  {
    YaxisTitle: string;
    Ymin: number;
    Ymax: number;
    YunitLabel: string;
    YunitSymbol:string;
    YDecimal:number;
    Y2axisTitle: string;
    Y2min: number;
    Y2max: number;
    Y2unitLabel: string;
    Y2unitSymbol;string;
    Y2Decimal:string;
    Y3axisTitle: string;
    Y3min: number;
    Y3max: number;
    Y3unitLabel: string;
    Y3unitSymbol:string;
    Y3Decimal:number;
    Y4axisTitle:string;
    Y4min:number;
    Y4max:number;
    Y4unitLabel: string;
    Y4unitSymbol:string;
    Y4Decimal:number;
    XaxisTitle:string;
    XunitLabel: string;
    XunitSymbol:string;
    XMin: number;
    XMax: number;


  }
  class Axis {
    AxisName: string;
    AxisTitle: string;
    UnitLabel: string;
    Step: string;
    Min: string;
    Max: string;
    
  }
  class ChartConfiguration {
    ChartType: string;
    AxisType: string;
    DefaultYAxis: Axis;
    Y2Axis: Axis;
    Y3Axis: Axis;
    XAxis: Axis;
  }
