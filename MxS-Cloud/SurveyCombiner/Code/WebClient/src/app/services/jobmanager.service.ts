import { Injectable } from "@angular/core";
import { DatabaseServerInfo } from "../models/DatabaseServerInfo";
import { CommunicationService } from "./communication.service";
import { SurveyCombinerResult } from "../models/SurveyCombinerResult";
import { DatabaseWellsInformation } from "../models/DatabaseWellsInformation";
import { NzNotificationService } from "ng-zorro-antd/notification";
import { MemoryProcessPayload } from "../models/MemoryProcessPayload";
import { MemoryProcessResponse } from "../models/MemoryProcessResponse";

@Injectable({
    providedIn: 'root'
})
export class JobManagerService {

    public databaseWellInfo: DatabaseWellsInformation;
    public memoryProcessData: MemoryProcessResponse;
    constructor(private _communicationService: CommunicationService, private _notificationService: NzNotificationService) {
    }

    public getWells() {
        let serverInfo: DatabaseServerInfo = new DatabaseServerInfo();
        serverInfo.serverName = '-LOCAL-';
        serverInfo.userName = '';
        serverInfo.password = '';

        return this._communicationService.getWells(JSON.stringify(serverInfo));
    }

    public process(memoryProcessPayload: MemoryProcessPayload) {
        this._communicationService.process(memoryProcessPayload).subscribe((data: SurveyCombinerResult<MemoryProcessResponse>) => {
            this.memoryProcessData = data.result;
        }, (err) => {
            this.handleError(err);
        });
    }

    public handleError(error) {
        this._notificationService.error('', error.error.detail, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 5000
        });
    }
}
