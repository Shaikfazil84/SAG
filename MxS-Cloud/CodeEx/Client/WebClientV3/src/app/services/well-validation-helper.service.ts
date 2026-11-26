import { Injectable } from '@angular/core';
import { CommunicationService } from './communication.service';
import { Well } from '../models/Well';
import { MessageConstants } from '../utilities/messageConstants';
import { MxSWaypointTypeEnum } from '../enums/MxSWaypointTypeEnum';
import { Run } from '../models/Runs';
import { Solution } from '../models/Solutions';
import { MxSPumpStatusFilter } from '../enums/MxSPumpStatusFilter';
import { MxSUnitSystemEnum } from '../enums/MxSUnitSystemEnum';
import { MxSFormatType } from '../enums/MxSFormatTypeEnum';
import { OdisseusToolCodeSection } from '../models/Odisseus/OdisseusToolCodeSection';
import { Waypoint } from '../models/Waypoint';
import { MxSConstant } from '../constants/MxSConstant';
import { UnitConverter } from '../utilities/UnitConverter';

@Injectable({
  providedIn: 'root',
})
export class WellValidationService {
  public formatTypeProperties: any[] = [];
  constructor(private _communicationService: CommunicationService) {
    this.getFormatTypeProperties();
  }

  public isWellValidToSave(
    well: Well,
    checkCanEdit: boolean,
    canEdit: boolean
  ): { isValidToSave: boolean; errorMessage: string } {
    if (checkCanEdit && !canEdit) {
      return {
        isValidToSave: false,
        errorMessage: `The well ${well.Name} cannot be saved as it's not locked or not locked by you.`,
      };
    }

    if (this.IsEndDepthLessThanStartDepth(well)) {
      return {
        isValidToSave: false,
        errorMessage: MessageConstants.EndDepthLessThanStartDepthMsg,
      };
    }
    const result = this.ContainsInvalidRules(well);
    if (result.isInValid) {
      return {
        isValidToSave: false,
        errorMessage: MessageConstants.ASAInvalidRulesMessage + '\n' + result.errorMessage,
      };
    }

    if (this.IsSolutionOverlap(well)) {
      return {
        isValidToSave: false,
        errorMessage: MessageConstants.SolutionOverlappingMessage,
      };
    }

    if (this.isWayPointOverlap(well, MxSWaypointTypeEnum.MFM)) {
      return {
        isValidToSave: false,
        errorMessage: MessageConstants.MFMOverlappingMessage,
      };
    }

    if (this.isWayPointOverlap(well, MxSWaypointTypeEnum.IFR1)) {
      return {
        isValidToSave: false,
        errorMessage: MessageConstants.IFR1OverlappingMessage,
      };
    }

    if (this.isToolCodeSectionsOverlap(well)) {
      return {
        isValidToSave: false,
        errorMessage: MessageConstants.ToolCodeSectionOverlappingMessage,
      };
    }
    return {
      isValidToSave: true,
      errorMessage: '',
    };
  }

  //Run

  private IsEndDepthLessThanStartDepth(well: Well): boolean {
    if (!well || !well.Runs) {
      return false;
    }
    let result = false;
    for (const run of well.Runs) {
      if (this.isEndDepthLessThanStartDepth(run)) {
        result = true;
        break;
      }
    }
    return result;
  }

  private isEndDepthLessThanStartDepth(run: Run): boolean {
    if (!run || !run?.Solutions) {
      return false;
    }

    let depthFailed = false;
    for (const solution of run.Solutions) {
      if (!this.areDepthsValid(solution)) {
        depthFailed = true;
        break;
      }
    }
    return depthFailed;
  }

  private areDepthsValid(solution: Solution): boolean {
    if (solution.EndDepth > solution.StartDepth) {
      return true;
    }
    return false;
  }

  //Solution

  private IsSolutionOverlap(well: Well) {
    if (!well || !well.Runs) {
      return false;
    }

    let result = false;
    for (const run of well.Runs) {
      if (this.isSolutionOverlap(run)) {
        result = true;
        break;
      }
    }
    return result;
  }

  private isSolutionOverlap(run: Run): boolean {
    if (!run || !run.Solutions) {
      return false;
    }

    let depthFailed = false;
    const solutions: Solution[] = [];

    for (let solution of run.Solutions) {
      if (this.areDepthsValid(solution)) {
        solutions.push(solution);
      } else {
        depthFailed = true;
      }
    }

    const onList = solutions.filter(item => item.PumpStatusFilter === MxSPumpStatusFilter.On);
    const offList = solutions.filter(item => item.PumpStatusFilter === MxSPumpStatusFilter.Off);
    const allList = solutions.filter(item => item.PumpStatusFilter === MxSPumpStatusFilter.All);

    const overlapOn = this.areSolutionsOverlap(onList);
    const overlapOff = this.areSolutionsOverlap(offList);
    const overlapAll = this.areSolutionsOverlap(allList);

    return overlapAll || overlapOff || overlapOn || depthFailed;
  }

  private areSolutionsOverlap(solutions: Solution[]): boolean {
    let result = false;

    solutions.sort((x, y) => x.StartDepth - y.StartDepth);

    for (let i = 0; i < solutions.length - 1; i++) {
      const s1 = solutions[i];

      for (let j = i + 1; j < solutions.length; j++) {
        const s2 = solutions[j];

        if (s1.StartDepth === s2.StartDepth) {
          s1.IsStartDepthValid = false;
          s2.IsStartDepthValid = false;
          result = true;
        }

        if (s2.StartDepth < s1.EndDepth) {
          s2.IsStartDepthValid = false;
          s1.IsEndDepthValid = false;
          result = true;

          if (s2.EndDepth <= s1.EndDepth) {
            s2.IsEndDepthValid = false;
          }
        }
      }
    }
    return result;
  }

  //ToolCodeSection

  private isToolCodeSectionsOverlap(well: Well) {
    let result = false;
    if (!well || !well.OdisseusToolCodeSections) {
      return result;
    }

    // Filter out deleted sections (assuming we don't have State enum, filter active sections)
    const toolCodeSections = well.OdisseusToolCodeSections.filter(x => !x.IsDeleted);

    for (const section of toolCodeSections) {
      if (!this.compareToolCodesDepth(section)) {
        return true;
      }
    }

    // Sort by StartDepth (PascalCase to match the model)
    toolCodeSections.sort((x, y) => {
      if (x.StartDepth > y.StartDepth) {
        return 1;
      }
      if (x.StartDepth < y.StartDepth) {
        return -1;
      }
      return 0;
    });

    for (let i = 0; i < toolCodeSections.length - 1; i++) {
      const w1 = toolCodeSections[i];

      for (let j = i + 1; j < toolCodeSections.length; j++) {
        const w2 = toolCodeSections[j];

        const W1StartDepth = parseFloat(
          this.IFR1GetPrecisionResult(
            w1.StartDepth,
            MxSUnitSystemEnum.English,
            MxSFormatType.MeasuredDepthDistance
          )
        );
        const W2StartDepth = parseFloat(
          this.IFR1GetPrecisionResult(
            w2.StartDepth,
            MxSUnitSystemEnum.English,
            MxSFormatType.MeasuredDepthDistance
          )
        );
        const W1EndDepth = parseFloat(
          this.IFR1GetPrecisionResult(
            w1.EndDepth,
            MxSUnitSystemEnum.English,
            MxSFormatType.MeasuredDepthDistance
          )
        );
        const W2EndDepth = parseFloat(
          this.IFR1GetPrecisionResult(
            w2.EndDepth,
            MxSUnitSystemEnum.English,
            MxSFormatType.MeasuredDepthDistance
          )
        );

        if (W1StartDepth === W2StartDepth) {
          w1.IsStartDepthValid = false;
          w2.IsStartDepthValid = false;
          result = true;
        }

        // check state
        if (W2StartDepth < W1EndDepth) {
          w2.IsStartDepthValid = false;
          w1.IsEndDepthValid = false;
          result = true;
          if (W2EndDepth <= W1EndDepth) {
            w2.IsEndDepthValid = false;
          }
        }
      }
    }
    return result;
  }

  private compareToolCodesDepth(toolCodeSection: OdisseusToolCodeSection): boolean {
    const startDepth = parseFloat(
      this.IFR1GetPrecisionResult(
        toolCodeSection.StartDepth,
        MxSUnitSystemEnum.English,
        MxSFormatType.MeasuredDepthDistance
      )
    );
    const endDepth = parseFloat(
      this.IFR1GetPrecisionResult(
        toolCodeSection.EndDepth,
        MxSUnitSystemEnum.English,
        MxSFormatType.MeasuredDepthDistance
      )
    );

    if (endDepth > startDepth) {
      toolCodeSection.IsStartDepthValid = true;
      toolCodeSection.IsEndDepthValid = true;
      return true;
    }
    toolCodeSection.IsStartDepthValid = false;
    toolCodeSection.IsEndDepthValid = false;
    return false;
  }

  //Waypoints

  public isWayPointOverlap(well: Well, type: MxSWaypointTypeEnum): boolean {
    let result = false;
    if (!well || !well.Waypoints) {
      return false;
    }

    const Waypoints = well.Waypoints.filter(x => x.Type === type);
    for (const waypoint of Waypoints) {
      if (!this.compareWaypointDepth(waypoint)) {
        return true;
      }
    }

    Waypoints.sort((a, b) => Number(a.StartDepth) - Number(b.StartDepth));

    for (let i = 0; i < Waypoints.length - 1; i++) {
      const w1 = Waypoints[i];

      for (let j = i + 1; j < Waypoints.length; j++) {
        const w2 = Waypoints[j];

        const W1StartDepth = parseFloat(
          this.IFR1GetPrecisionResult(
            Number(w1.StartDepth),
            MxSUnitSystemEnum.English,
            MxSFormatType.MeasuredDepthDistance
          )
        );
        const W2StartDepth = parseFloat(
          this.IFR1GetPrecisionResult(
            Number(w2.StartDepth),
            MxSUnitSystemEnum.English,
            MxSFormatType.MeasuredDepthDistance
          )
        );
        const W1EndDepth = parseFloat(
          this.IFR1GetPrecisionResult(
            Number(w1.EndDepth),
            MxSUnitSystemEnum.English,
            MxSFormatType.MeasuredDepthDistance
          )
        );
        const W2EndDepth = parseFloat(
          this.IFR1GetPrecisionResult(
            Number(w2.EndDepth),
            MxSUnitSystemEnum.English,
            MxSFormatType.MeasuredDepthDistance
          )
        );

        if (W1StartDepth == W2StartDepth) {
          w1.IsStartDepthValid = false;
          w2.IsStartDepthValid = false;
          result = true;
        }

        if (W2StartDepth < W1EndDepth) {
          w2.IsStartDepthValid = false;
          w1.IsEndDepthValid = false;
          result = true;
          if (W2EndDepth <= W1EndDepth) {
            w2.IsEndDepthValid = false;
          }
        }
      }
    }
    return result;
  }

  private compareWaypointDepth(waypoint: Waypoint): boolean {
    const StartDepth = parseFloat(
      this.IFR1GetPrecisionResult(
        Number(waypoint.StartDepth),
        MxSUnitSystemEnum.English,
        MxSFormatType.MeasuredDepthDistance
      )
    );
    const EndDepth = parseFloat(
      this.IFR1GetPrecisionResult(
        Number(waypoint.EndDepth),
        MxSUnitSystemEnum.English,
        MxSFormatType.MeasuredDepthDistance
      )
    );

    if (EndDepth > StartDepth) {
      waypoint.IsStartDepthValid = true;
      waypoint.IsEndDepthValid = true;
      return true;
    }
    waypoint.IsStartDepthValid = false;
    waypoint.IsEndDepthValid = false;
    return false;
  }

  public areWayppointDepthValid(waypoint: Waypoint): Waypoint {
    const StartDepth = parseFloat(
      this.IFR1GetPrecisionResult(
        Number(waypoint.StartDepth),
        MxSUnitSystemEnum.English,
        MxSFormatType.MeasuredDepthDistance
      )
    );
    const EndDepth = parseFloat(
      this.IFR1GetPrecisionResult(
        Number(waypoint.EndDepth),
        MxSUnitSystemEnum.English,
        MxSFormatType.MeasuredDepthDistance
      )
    );

    if (EndDepth > StartDepth) {
      waypoint.IsStartDepthValid = true;
      waypoint.IsEndDepthValid = true;
    } else {
      waypoint.IsStartDepthValid = false;
      waypoint.IsEndDepthValid = false;
    }
    return waypoint;
  }

  // ASA rules
  private ContainsInvalidRules(well: Well): { isInValid: boolean; errorMessage: string } {
    const errorMessage: string[] = [];
    let isInValid = false;

    if (!well) {
      return { isInValid: true, errorMessage: 'The well is not selected' };
    } else {
      for (const run of well.Runs) {
        for (const runSolution of run.Solutions) {
          const result = this.containsInvalidASARulesAndASAPreconditionRules(runSolution);

          if (result.isInValid) {
            isInValid = true;
            errorMessage.push(result.errorMessage);
          }
        }
      }
    }

    return {
      isInValid,
      errorMessage: errorMessage.join('\n'),
    };
  }

  public containsInvalidASARulesAndASAPreconditionRules(solution: Solution): {
    isInValid: boolean;
    errorMessage: string;
  } {
    let errorMessage = '';
    const ruleNames: Set<string> = new Set();

    if (solution.ASARules) {
      for (const asaRule of solution.ASARules) {
        const lhs = asaRule?.LHS?.toString()?.trim() || '';
        const rhs = asaRule?.RHS?.toString()?.trim() || '';
        if (!lhs || !rhs) {
          errorMessage += `${asaRule.RuleName} is InValid\n`
        }
        else if (asaRule.IsValidRule === undefined || asaRule.IsValidRule === false) {
          errorMessage += `${asaRule.RuleName} is InValid\n`;
        }

        

        if (asaRule.RuleName) {
          ruleNames.add(asaRule.RuleName.toLowerCase());
        }
      }
    }

    if (solution.ASAPreconditionRules) {
      for (const preConditionRule of solution.ASAPreconditionRules) {
        const lhs = preConditionRule?.LHS?.toString()?.trim() || '';
        const rhs = preConditionRule?.RHS?.toString()?.trim() || '';
        if (!lhs || !rhs) {
          errorMessage += `${preConditionRule.RuleName} is InValid\n`
        } else if (preConditionRule.IsValidRule === undefined || preConditionRule.IsValidRule === false) {
          errorMessage += `${preConditionRule.RuleName} is InValid\n`;
        }

       
        if (preConditionRule.RuleName) {
          ruleNames.add(preConditionRule.RuleName.toLowerCase());
        }
      }
    }


    if (ruleNames.size < ((solution.ASARules?.length || 0) + (solution.ASAPreconditionRules?.length || 0))) {
      errorMessage += "The rule and pre condition names are not unique\n";
    }

    return {
      isInValid: errorMessage.length > 0,
      errorMessage,
    };
  }

  private IFR1GetPrecisionResult(
    depth: number,
    english: MxSUnitSystemEnum,
    measuredDepthDistance: MxSFormatType
  ): string {
    let resultValue = depth;
    let currentUnitName = '';

    const formaType = this.formatTypeProperties.find(i => i.Type === Number(measuredDepthDistance));
    if (english !== undefined) {
      const sourceUnit = MxSUnitSystemEnum.English;
      currentUnitName = this.getCurrentUnitName(english);
      resultValue = this.calculateResultValue(
        currentUnitName,
        resultValue,
        sourceUnit,
        measuredDepthDistance
      );
    }
    return this.formatResultValue(formaType, currentUnitName, resultValue);
  }

  private getCurrentUnitName(english: MxSUnitSystemEnum): string {
    let currentUnitName = MxSUnitSystemEnum[english];

    if (currentUnitName === MxSConstant.EnglishUnit) {
      currentUnitName = MxSConstant.DEPTHUNITENGLISH;
    }

    if (currentUnitName === MxSConstant.MetricUnit) {
      currentUnitName = MxSConstant.DEPTHUNITMETRIC;
    }

    return currentUnitName;
  }

  private calculateResultValue(
    currentUnitName: string,
    resultValue: number,
    sourceUnit: MxSUnitSystemEnum,
    formatType: MxSFormatType
  ) {
    switch (currentUnitName) {
      case MxSConstant.DEPTHUNITENGLISH:
      case MxSConstant.EnglishUnit:
        break;
      case MxSConstant.DEPTHUNITMETRIC:
      case MxSConstant.MetricUnit:
        const targetUnit = MxSUnitSystemEnum.Metric;
        resultValue = UnitConverter.convert(sourceUnit, targetUnit, resultValue, formatType);
        break;
      default:
        break;
    }
    return resultValue;
  }

  private getRoundValueByPrecision(value: number, precision: number): number {
    const factor = Math.pow(10, precision);
    const roundedValue = Math.round(value * factor) / factor;

    if ((value * factor) % 1 === 0.5) {
      return value > 0 ? Math.ceil(roundedValue) : Math.floor(roundedValue);
    }

    return roundedValue;
  }

  private formatResultValue(
    formatTypeProperties: any,
    currentUnitName: string,
    resultValue: number
  ): string {
    let precision: number;

    const format = formatTypeProperties.Formats.find(f => f.UnitName === currentUnitName);
    if (format) {
      precision = format.Precision;
    } else {
      precision =
        formatTypeProperties.Formats.length > 0 ? formatTypeProperties.Formats[0].Precision : 0;
    }

    resultValue = this.getRoundValueByPrecision(resultValue, precision);
    return resultValue.toFixed(precision);
  }

  getFormatTypeProperties() {
    this._communicationService.getFormatTypeProperties().subscribe((data: any) => {
      if (data) {
        this.formatTypeProperties = data;
      }
    });
  }

  
}