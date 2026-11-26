import { MxSTimeZoneTypes } from "../enums/MxSTimeZoneTypes";
import { TemplateConfigurationBase } from "./TemplateConfigurationBase";

export interface ExportTemplateConfiguration {
    OutputFolder: string;
    TimeZoneType: MxSTimeZoneTypes;
    TemplateContent: string;
    ColumnWidths: string;
    ExportNonDefinitiveSurveys: boolean;
    IsActive: boolean;
}