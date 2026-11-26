import { CorrectedSurvey } from "./CorrectedSurvey";
import { DataModelBase } from "./DataModelBase";

export class BGSDataPoint extends DataModelBase{
    CorrectedSurveyId: any;
    CorrectedSurvey: CorrectedSurvey;
    TVDss: number;
    Date: Date;
    Latitude: number;
    Longitude: number;
    Declination: number;
    Inclination: number;
    TotalIntensity: number;
}
