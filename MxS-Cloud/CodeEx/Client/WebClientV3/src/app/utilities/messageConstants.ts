
export class MessageConstants {
    static SolutionOverlappingMessage = "Well cannot be saved as there are overlapping solutions.";
    static MFMOverlappingMessage = "Well cannot be saved as there are overlapping MFM waypoints.";
    static IFR1OverlappingMessage = "Well cannot be saved as there are overlapping IFR1 waypoints.";
    static ASAInvalidRulesMessage = "Well cannot be saved as there are invalid rules.";
    static ToolCodeSectionOverlappingMessage = "Well cannot be saved as there are overlapping ToolCodeSections.";
    
    static ErrorDeleteSurvey = "Error while deleting the survey :";
    static ConfirmDeleteSurvey = "The deletion of surveys will be automatically saved to the server along with other pending changes.\n Are you sure you want to delete survey(s)?";
    static SurveysNotDeletedError = "Surveys cannot be deleted. Error while saving the data";
    static SurveysNotDeletedIdMismatch = "Surveys cannot be deleted because of survey ID's mismatch";
    static SurveysDeletedSuccessfully = "Surveys deleted successfully";
    static StartRowNumberMismatch = "Start Row Data cannot be greater than {0}.";
    static EndDepthLessThanStartDepthMsg = "End Depth is less than the Start Depth in Solutions";
    static EndDepthLessThanStartDepthMsgForRun = "Start Depth should be less than End Depth";
    static EndTimeLessThanStartTimeMsgForRun = "Start Time should be less than End Time";
    static ConfirmDeleteASARule = "Are you sure you want to delete Rule(s)?";
    static ConfirmDeletePreConditionRule = "Are you sure you want to delete PreConditionRule(s)?";
    static EndTimeLessThanStartTimeObservatoryQueryMsg = "Start Time should be less than End Time";
    
    // Coordinate mismatch validation
    static CoordinateMismatchMessage = "The imported Cartesian coordinates do not convert to the imported Geographic coordinates using the grid system '{0}'.<br/><br/>" +
        "Do you wish to preserve the Cartesian coordinates or the Geographic coordinates?<br/><br/>" +
        "Click \"Yes\" to preserve the Cartesian coordinates.<br/>" +
        "Click \"No\" to preserve the Geographic coordinates.<br/>" +
        "Click \"Cancel\" to keep both (no conversion).";
}


