import { MxSConstant } from "../constants/MxSConstant";
import { MxSFormatType } from "../enums/MxSFormatTypeEnum";
import { MxSUnitSystemEnum } from "../enums/MxSUnitSystemEnum";

export class UnitConverter {

    public static convert(source: MxSUnitSystemEnum, target: MxSUnitSystemEnum, value: number, formatType: MxSFormatType): number {
        if (source === target) {
            return value;
        }

        if (
            formatType !== MxSFormatType.Temperature &&
            formatType !== MxSFormatType.MagneticFluxDensity &&
            formatType !== MxSFormatType.MeasuredDepthDistance &&
            formatType !== MxSFormatType.Area &&
            formatType !== MxSFormatType.PerDepth &&
            formatType !== MxSFormatType.BoreholeDiameter &&
            formatType !== MxSFormatType.Density &&
            formatType !== MxSFormatType.Uncertainty &&
            formatType !== MxSFormatType.UncertaintyCovValue
        ) {
            return value;
        }

        if (formatType === MxSFormatType.Temperature) {

            if (source === MxSUnitSystemEnum.English && target === MxSUnitSystemEnum.Metric) {
                return (value - 32) / 1.8;
            }

            return value * 1.8 + 32;
        }

        if (formatType === MxSFormatType.MagneticFluxDensity) {

            if (source === MxSUnitSystemEnum.English && target === MxSUnitSystemEnum.Metric) {
                return value / (MxSConstant.FEETTOMETRIC * MxSConstant.FEETTOMETRIC);
            }

            return value / (MxSConstant.METRICTOFEET * MxSConstant.METRICTOFEET);
        }
        if (formatType === MxSFormatType.PerDepth) {
            if (source === MxSUnitSystemEnum.English && target === MxSUnitSystemEnum.Metric) {
                return value / MxSConstant.FEETTOMETRIC;
            }

            return value / MxSConstant.METRICTOFEET;
        }


        if (formatType === MxSFormatType.Area || formatType === MxSFormatType.UncertaintyCovValue) {
            if (source === MxSUnitSystemEnum.English && target === MxSUnitSystemEnum.Metric) {
                return value * MxSConstant.FEETTOMETRIC * MxSConstant.FEETTOMETRIC;
            }

            return value * MxSConstant.METRICTOFEET * MxSConstant.METRICTOFEET;
        }

        if (formatType === MxSFormatType.BoreholeDiameter) {
            if (source === MxSUnitSystemEnum.English && target === MxSUnitSystemEnum.Metric) {
                return value * MxSConstant.INCHTOCM;
            }

            return value * MxSConstant.CMTOINCH;
        }


        if (formatType === MxSFormatType.Density) {
            if (source === MxSUnitSystemEnum.English && target === MxSUnitSystemEnum.Metric) {
                return value * MxSConstant.PoundPerCubicFeetToKgPerCubicMeter;
            }

            return value * MxSConstant.KgPerCubicMeterToPoundPerCubicFeet;
        }

        if (source === MxSUnitSystemEnum.English && target === MxSUnitSystemEnum.Metric) {
            return value * MxSConstant.FEETTOMETRIC;
        }

        return value * MxSConstant.METRICTOFEET;
    }
}
