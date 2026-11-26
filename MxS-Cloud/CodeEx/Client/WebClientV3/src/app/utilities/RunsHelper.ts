import { MxSAzimuthTypeEnum } from "../enums/MxSAzimuthTypeEnum";
import { MxSCazandraSolution } from "../enums/MxSCazandraSolution";
import { MxSDynamicQCModes } from "../enums/MxSDynamicQCModes";
import { MxSIcarusSolution } from "../enums/MxSIcarusSolution";
import { MxSInclinationSolutionType } from "../enums/MxSInclinationSolutionType";
import { MxSMagneticModelType } from "../enums/MxSMagneticModelType";
import { MxSMSA } from "../enums/MxSMSA";
import { MxSOperatorsEnum } from "../enums/MxSOperatorsEnum";
import { MxSQCType } from "../enums/MxSQCType";
import { MxSSolutionService } from "../enums/MxSSolutionService";
import { MxSSolutionType } from "../enums/MxSSolutionType";
import { MxSToolTypeOptions } from "../enums/MxSToolTypeOptions";
import { MaxSurveyPreConditionRule } from "../models/MaxSurveyPreConditionRule";
import { MaxSurveyRule } from "../models/MaxSurveyRule";
import { Run } from "../models/Runs";
import { Solution } from "../models/Solutions";
import { v4 as uuidv4 } from 'uuid';
import { Well } from "../models/Well";

export class RunsHelper {
    
    public static getLatitude(well: Well): number {
        // Check if the Well property is set, return its Latitude or 0 if Well is null or undefined
        return well ? well.Latitude : 0;
    }
    public static isIcarusToolType(run: Run): boolean {
        // Check if the ToolType is not PCD and not NotAvailable
        return run.ToolType !== MxSToolTypeOptions.PCD && run.ToolType !== MxSToolTypeOptions.NotAvailable;
    }

    public static fillDefaultDynamicQCParameter(solution:Solution): Solution {
        solution.MagneticReference = MxSMagneticModelType.BGGM;
        solution.Mode = MxSDynamicQCModes.BasicMode;
        solution.Sigma = 2;
        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        solution.MSA = MxSMSA.No;
        solution.RunDynamicQC = false;
//    solution Rick; values taken from the client RunSolutionPropertiesViewModel method AddSolution.
        solution.SolutionType = MxSSolutionType.ShortCollar;
        solution.QCType = MxSQCType.Static;
        solution.IsQCTypeEnabled = true;
        solution.InclinationSolution = MxSInclinationSolutionType.Raw;
        solution.StartTime = new Date();
        solution.EndTime = new Date();
        solution.IcarusStationsCount = 9;
        solution.ConsecutiveStation = 9;
        solution.Service = MxSSolutionService.MFM;
        solution.CazandraSolution = MxSCazandraSolution.AzimuthLongCollarMavRaw;
        solution.IcarusSolution = MxSIcarusSolution.RAW;
        solution.TheoreticGravity = 1;
        return solution;
    }
    

    public static addMaxSurveyPreConditionRule(solution: Solution, rule: MaxSurveyPreConditionRule): Solution {
        // Generate new unique IDs to avoid duplicate key constraints
        rule.Id = uuidv4();
        if (!rule.PreConditionMapId) {
            rule.PreConditionMapId = uuidv4();
        }
        rule.SolutionId = solution.Id; // Set the reference to the solution
        solution.ASAPreconditionRules.push(rule); // Add the rule to the list
        return solution;
    }

    public static addMaxSurveyRule(solution: Solution, rule: MaxSurveyRule,userName:string): Solution {
       // rule.Solution = solution; // Set the reference to the solution

        // Check if a "None" pre-condition rule exists
        let nonePreConditionRule: MaxSurveyPreConditionRule = solution.ASAPreconditionRules.find(p => p.RuleName === "None");

        // If "None" pre-condition rule does not exist, create and add it
        if (!nonePreConditionRule) {
            nonePreConditionRule = new MaxSurveyPreConditionRule();
            nonePreConditionRule.RuleName = "None",
                nonePreConditionRule.LHS = "1",
                nonePreConditionRule.Operator = MxSOperatorsEnum.Equals,
                nonePreConditionRule.RHS = "1",
                nonePreConditionRule.IsValidRule = true,
                nonePreConditionRule.SolutionId = solution.Id,
                nonePreConditionRule.CreatedTime = getUTCNow();
                nonePreConditionRule.LastEditedTime = getUTCNow();
                nonePreConditionRule.CreatedBy = userName;
                nonePreConditionRule.LastEditedBy = userName;
                nonePreConditionRule.Id = uuidv4();
                nonePreConditionRule.PreConditionMapId = uuidv4(); // Generate mapping ID for None rule
                solution.ASAPreconditionRules.push(nonePreConditionRule as MaxSurveyPreConditionRule);
                
        }
        
        
       

        // If the rule does not have a pre-condition rule, assign the "None" rule
        if (!rule.PreConditionRule) {
            rule.PreConditionRule = nonePreConditionRule;
            rule.PreConditionMapId = nonePreConditionRule.PreConditionMapId; // Set the mapping ID
        }

        // Generate new unique ID to avoid duplicate key errors
        rule.Id = uuidv4();
        rule.SolutionId = solution.Id;
        
        // Add the rule to the ASARules list
        solution.ASARules.push(rule);
        return solution;

    
    }
    
    
}
export function getUTCNow(): Date {
    // Date.now() returns UTC milliseconds, so just create a Date from it
    // JavaScript Date objects are always stored as UTC milliseconds internally
    return new Date();
  }

