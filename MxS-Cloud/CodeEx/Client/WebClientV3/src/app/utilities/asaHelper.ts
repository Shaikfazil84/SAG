import { Injectable } from "@angular/core";
import { MxSOperatorsEnum } from "../enums/MxSOperatorsEnum";
import { MaxSurveyPreConditionRule } from "../models/MaxSurveyPreConditionRule";
import { MaxSurveyRule } from "../models/MaxSurveyRule";
import { Solution } from "../models/Solutions";
import { MxSLogicalConditionEnum } from "../enums/MxSLogicalConditionEnum";
import { v4 as uuidv4 } from 'uuid';
import { ASAExportInformation } from "../models/ASAExportInformation";
import { RuleBase } from "../models/RuleBase";
import { Precondition } from "../models/Admin/Precondition";


@Injectable({
    providedIn: 'root'
})
export class ASAHelper {

    public generateNewASARuleName(prefix: string, isPrecondition: boolean, _selectedSolution: Solution): string {
        let ruleName = '';
        let fullname: string;
        let found = false;
        let index = 1;
        const rules = isPrecondition ? _selectedSolution.ASAPreconditionRules : _selectedSolution.ASARules;
        do {
            fullname = `${prefix} ${index}`;
            found = rules.some((x: { RuleName: string }) => x.RuleName.toLowerCase() === fullname.toLowerCase());
            index++;
        } while (found);

        return !found ? fullname : '';
    }

    /**
     * Check if a rule with the given name already exists in the solution.
     */
    public isRuleNameDuplicate(ruleName: string, isPrecondition: boolean, solution: Solution): boolean {
        if (!ruleName || !solution) return false;
        const rules = isPrecondition ? solution.ASAPreconditionRules : solution.ASARules;
        return rules?.some((r: { RuleName: string }) => r.RuleName?.toLowerCase() === ruleName.toLowerCase()) ?? false;
    }

    /**
     * Ensure the rule name is unique within the solution. If a duplicate exists, append a numeric suffix.
     */
    public ensureUniqueRuleName(ruleName: string, isPrecondition: boolean, solution: Solution): string {
        if (!this.isRuleNameDuplicate(ruleName, isPrecondition, solution)) {
            return ruleName;
        }
        const rules = isPrecondition ? solution.ASAPreconditionRules : solution.ASARules;
        let index = 2;
        let uniqueName: string;
        do {
            uniqueName = `${ruleName} (${index})`;
            index++;
        } while (rules?.some((r: { RuleName: string }) => r.RuleName?.toLowerCase() === uniqueName.toLowerCase()));
        return uniqueName;
    }

    public addMaxSurveyPreConditionRule(rule: MaxSurveyPreConditionRule, solution: Solution): void {
        if (!rule) {
            return;
        }

        rule.Id = uuidv4();
        rule.SolutionId = solution.Id;
        solution.ASAPreconditionRules.push(rule);
        solution.ASAPreconditionRules = [...solution.ASAPreconditionRules]
    }
    public addMaxSurveyRule(rule: MaxSurveyRule, solution: Solution): void {
        //rule.Solution = solution;
        const nonePreConditionRule = solution.ASAPreconditionRules.find(p => p.RuleName === 'None');
        if (!nonePreConditionRule) {
            this.addMaxSurveyPreConditionRule({
                RuleName: 'None',
                LHS: '1',
                Operator: MxSOperatorsEnum.Equals,
                RHS: '1',
                IsValidRule: true,
                UnitSystem: '',
                PreConditionMapId: uuidv4()
            } as MaxSurveyPreConditionRule, solution);
            rule.PreConditionRule = solution.ASAPreconditionRules.find(p => p.RuleName === 'None')
            rule.PreConditionMapId = rule.PreConditionRule?.PreConditionMapId ;
        }
        if (!rule.PreConditionRule) {
            const preConditionRuleCopy = Object.assign({}, nonePreConditionRule);
            rule.PreConditionRule = preConditionRuleCopy;
            rule.PreConditionMapId = preConditionRuleCopy.PreConditionMapId;
        }

        // Always generate new unique ID to avoid duplicate key errors
        rule.Id = uuidv4();
        rule.SolutionId = solution.Id;
        solution.ASARules.push(rule);
        solution.ASARules = [...solution.ASARules]
    }

    public addPreConditionRule(solution: Solution): void {
        let preConditionrule = new MaxSurveyPreConditionRule();
        preConditionrule.LogicalCondition = MxSLogicalConditionEnum.And;
        preConditionrule.RuleName = this.generateNewASARuleName('NewPreRule', true, solution);
        preConditionrule.Operator = MxSOperatorsEnum.Equals;
        preConditionrule.PreConditionMapId = uuidv4();
        this.addMaxSurveyPreConditionRule(preConditionrule, solution);
    }

    public importRules(selectedSolution: Solution, importedData: ASAExportInformation): { addedCount: number; skippedCount: number } {
        if (!selectedSolution) {
            throw new Error('No solution selected');
        }

        if (!importedData) {
            throw new Error('No import data provided');
        }
        let addedCount = 0;
        let skippedCount = 0;
        try {
            const preConditionRulesFromImport: Map<string, MaxSurveyPreConditionRule> = new Map();
            const nonePreConditionRule = selectedSolution.ASAPreconditionRules.find(
                preconditionRule => preconditionRule.RuleName === 'None'
            );
            if (importedData.ASAPreconditionRules && importedData.ASAPreconditionRules.length > 0) {
                importedData.ASAPreconditionRules.forEach(preConditionRule => {
                    let newPreConditionRule: MaxSurveyPreConditionRule | null = null;

                    if (preConditionRule.RuleName === 'None') {
                        if (!nonePreConditionRule) {
                            newPreConditionRule = new MaxSurveyPreConditionRule();
                            Object.assign(newPreConditionRule, preConditionRule);
                            newPreConditionRule.IsMandatory = false;
                            this.addMaxSurveyPreConditionRule(newPreConditionRule, selectedSolution);
                        } else {
                            newPreConditionRule = nonePreConditionRule;
                        }
                    } else {
                        // Skip if a precondition rule with the same name already exists
                        const existingByName = selectedSolution.ASAPreconditionRules.find(
                            p => p.RuleName?.toLowerCase() === preConditionRule.RuleName?.toLowerCase()
                        );
                        if (existingByName) {
                            newPreConditionRule = existingByName;
                        } else {
                            newPreConditionRule = new MaxSurveyPreConditionRule();
                            Object.assign(newPreConditionRule, preConditionRule);
                            newPreConditionRule.IsMandatory = false;
                            newPreConditionRule.PreConditionMapId = uuidv4();
                            this.addMaxSurveyPreConditionRule(newPreConditionRule, selectedSolution);
                        }
                    }

                    if (newPreConditionRule) {
                        preConditionRulesFromImport.set(preConditionRule.PreConditionMapId, newPreConditionRule);
                    }
                });
            }

            if (importedData.ASARules && importedData.ASARules.length > 0) {
                importedData.ASARules.forEach(importedRule => {
                    // Skip if a rule with the same name already exists
                    if (this.isRuleNameDuplicate(importedRule.RuleName, false, selectedSolution)) {
                        skippedCount++;
                        return;
                    }

                    const newRule = new MaxSurveyRule();
                    Object.assign(newRule, importedRule);
                    newRule.IsMandatory = false;
                    newRule.Id = uuidv4();
                    newRule.SolutionId = selectedSolution.Id;

                    if (importedRule.PreConditionMapId && preConditionRulesFromImport.has(importedRule.PreConditionMapId)) {
                        const mappedPreConditionRule = preConditionRulesFromImport.get(importedRule.PreConditionMapId);
                        if (mappedPreConditionRule) {
                            newRule.PreConditionRule = mappedPreConditionRule;
                            newRule.PreConditionMapId = mappedPreConditionRule.PreConditionMapId;
                        }
                    } else {
                        newRule.PreConditionRule = nonePreConditionRule || null;
                        newRule.PreConditionMapId = nonePreConditionRule?.PreConditionMapId || '';
                    }
                    this.addMaxSurveyRule(newRule, selectedSolution);
                    addedCount++;
                });
            }
        } catch (error) {
            console.error('An error occurred while importing rules:', error);
            throw error;
        }
        return { addedCount, skippedCount };
    }

    validateRuleExpression(rule: RuleBase): boolean | null {
        try {
            // A basic comparison of the LHS and RHS strings
            return rule.LHS === rule.RHS;
        } catch (error) {
            console.error('Error validating rule expression:', error);
            return null;
        }
    }

    validateASARules(solution: Solution): void {
        // Validate ASARules
        solution.ASARules.forEach((asaRule: MaxSurveyRule) => {
            asaRule.IsValidRule = this.validateRuleExpression(asaRule);
        });

        // Validate ASAPreconditionRules
        solution.ASAPreconditionRules.forEach((preConditionRule: MaxSurveyPreConditionRule) => {
            preConditionRule.IsValidRule = this.validateRuleExpression(preConditionRule);
        });
    }
}
