
export class ThirdPartyWell {
    Id: string;
    WellName: string;
    Status: string;
    Customer: string;
    Company: string;
    Rig: string;
    Easting: number;
    Northing: number;
    Elevation: number;
    Latitude: string;
    Longitude: string;
    TotalCorrection: number;
    NorthReference: string;
    UnitSystem: string;
    Headers: {
        Northing: string;
        Easting: string;
        Elevation: string;
    };
    CorrectedDefinitiveSurveys: {           //TODO: need to change soon;
        Columns: any,
        Rows: any
    } = {
        Columns: [],
        Rows: []
    };
    RawSurveys: {
        Columns: any,
        Rows: any
    } = {
        Columns: [],
        Rows: []
    };
    isAddToDashboardBtnDisable : boolean;
    isSignalrDataUpdated : boolean;
    isErrorMessageAvailable : boolean ;
    errorMessage : string ;
    sinceLastSurvey : any;
    depth : number;
    rawSurveyDepth : number;
    totalSurveys : number;
    totalCorrectedSurveys : number;
    depthUnit : string = '(ft)';
}
