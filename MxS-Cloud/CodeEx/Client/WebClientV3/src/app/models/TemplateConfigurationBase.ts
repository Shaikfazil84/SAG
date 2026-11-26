import { MxSTemplateType } from "../enums/MxSTemplateType";

export interface TemplateConfigurationBase {
    UnitSystem: string;
    Id: string;
    WellId: string;
    Description: string;
    TemplateName: string;
    ImportFileName: string;
    IsActive: boolean;
    IsDefault: boolean;
    ChangesMade: string;
    ROC: string;
    CreatedBy: string,
    CreatedTime: string,
    LastEditedBy: string,
    LastEditedTime: string,
    TemplateType: MxSTemplateType;
}
