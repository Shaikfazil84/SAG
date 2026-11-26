
export class ImportSurveyResult {
    constructor(){
        this.importGridData = new SurveyGrid();
        this.resultsGridData = new SurveyGrid();
    }
    importId: string;
    showPreview: boolean;
    importGridData: SurveyGrid;
    resultsGridData: SurveyGrid;
}

export class SurveyGrid {
    constructor(){
        this.columns = [];
        this.rows = [];
    }
    columns: string[];
    rows: SurveyRowData[];
}

export class SurveyRowData {
    constructor(){
        this.values = [];
    }
    values: GridData[];
}

export class GridData {
    value: any;
    toolTip: string;
    state: number;
}
