
export class ImportSurveyResult {
    constructor(){
        this.ImportGridData = new SurveyGrid();
        this.ResultsGridData = new SurveyGrid();
    }
    ImportId: string;
    ShowPreview: boolean;
    ImportGridData: SurveyGrid;
    ResultsGridData: SurveyGrid;
}

export class SurveyGrid {
    constructor(){
        this.Columns = [];
        this.Rows = [];
    }
    Columns: string[];
    Rows: SurveyRowData[];
}

export class SurveyRowData {
    constructor(){
        this.Values = [];
    }
    Values: GridData[];
}

export class GridData {
    Value: any;
    ToolTip: string;
    State: number;
}
