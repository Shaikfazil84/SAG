export class ChartAxisScale {
    actualMin: number = NaN;
    actualMax: number = NaN;
    actualStep: number = NaN;
    defaultMin: number = NaN;
    defaultMax: number = NaN;
    defaultStep: number = NaN;
    decimalPlaces: number = 2;
    tickMark: number = 1;
    interlaced: boolean = false;
    interlacedColor: string = '#808080';
    splitLine: {
        show: boolean,
        lineStyle: {
            color: string,
            width: number,
            type: any
        }
    } = {
        show: true,
        lineStyle: {
            color: "#808080",
            width: 0.5,
            type: "solid"
        }
    };
    splitArea: {
        show: boolean,
        areaStyle: {
            color: string[]
        }
    } = {
        show: false,
        areaStyle: {
            color: ['rgba(200, 200, 200, 0.3)', 'transparent']
        }
    };
  }
  