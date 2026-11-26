export class DefaultFourthYAxisConfiguration {
    type: any = 'value';
    min: number | null = NaN;
    max: number | null = NaN;
    interval: number | null = NaN;
    name: string = '';
    decimalPlaces : number = 2;
    minorTick: {
        show: boolean,
        splitNumber: number
    } = {
        show: true,
        splitNumber: 0.5
    };
    splitLine: {
        show: boolean,
        lineStyle: {
            color: string,
            width: number,
            type: string
        }
    } = {
        show: true,
        lineStyle: {
            color: "#808080",
            width: 0.5,
            type: "solid"
        }
    };
    splitNumber: number = 20;
    nameTextStyle = {
        color: '#ffffff'
    };
    axisLine = {
        lineStyle: {
            color: '#eee'
        }
    };
    nameLocation: any = 'middle';
    nameGap: number = 35;
    minorSplitLine: {
        show: boolean,
        lineStyle: {
            color: string,
            width: number,
            type: string
        }
    } = {
        show: true,
        lineStyle: {
            color: "#ddd",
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

    constructor(config: Partial<DefaultFourthYAxisConfiguration> = {}) {
        // Override default values with provided configuration
        Object.assign(this, config);
    }
}
