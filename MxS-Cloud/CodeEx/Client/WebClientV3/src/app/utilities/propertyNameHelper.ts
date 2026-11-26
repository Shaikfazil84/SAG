export class propertyNameHelper {

    public static propertyToTableName: Map<string, string> = new Map([
    ["Well", "Well"],
    ["Runs", "Run"],
    ["Waypoints", "Waypoint"],
    ["Solutions", "Solution"],
    ["ShortSurveys", "ShortSurvey"],
    ["RawSurveys", "RawSurvey"],
    ["ASARules", "MaxSurveyRule"],
    ["ASAPreconditionRules", "MaxSurveyPreConditionRule"],
    ["PlanSurveys", "PlanSurvey"],
    ["CorrectedSurvey", "CorrectedSurvey"],
    ["BgsDataPoints", "BgsDataPoint"],
    ["Values", "CorrectedSurveyValues"],
    ["RuleSetResponse", "MaxSurveyRuleSetResponse"],
    ["MaxSurveyRuleSetResponse", "MaxSurveyRuleSetResponse"],
    ["RulesResponse", "MaxSurveyRuleResponse"],
    ["ActionResults", "MaxSurveyActionResult"],
    ["UncertaintyValues", "Uncertainty"],
    ["OdisseusToolCodeSections", "OdisseusToolCodeSection"],
    ["OdisseusToolCodeParams", "OdisseusToolCodeParams"],
    ["OdisseusToolCode", "OdisseusToolCode"],
    ["OdisseusToolCodeParameters", "OdisseusToolCodeParams"]
]);


}
