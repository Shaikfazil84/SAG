export class ThirdPartyIfsRunOption {
    RunId: string;
    RunNumber: string;
    SerialNumber: string;
    SessionId: string;
}

export class ThirdPartyIfsResult {
    Id: string;
    WellName: string;
    InsiteWellId: string;
    UnitSystem: string;
    DepthUnit: string;
    Runs: Array<ThirdPartyIfsRunOption> = new Array<ThirdPartyIfsRunOption>();
    SelectedRunId: string;
    SelectedRunNumber: string;
    SelectedSerialNumber: string;
    IfsInputs: {
        Columns: any,
        Rows: any
    } = {
        Columns: [],
        Rows: []
    };
    IfsResults: {
        Columns: any,
        Rows: any
    } = {
        Columns: [],
        Rows: []
    };
    IsApproved: boolean = false;
}
