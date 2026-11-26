import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { MemoryProcessPayload } from "../models/MemoryProcessPayload";

@Injectable({
    providedIn: 'root'
})
export class CommunicationService {

    constructor(private _http: HttpClient) {

    }

    public getVersion() {
        return this._http.get(`${environment.baseUrl}/version`);
    }

    public getWells(serverInfo: string) {
        const headers = new HttpHeaders().set('databaseServerInfo', serverInfo);
        return this._http.get(`${environment.baseUrl}/job-manager/wells`,{headers});
    }

    public process(memoryProcessPayload: MemoryProcessPayload) {
        return this._http.post(`${environment.baseUrl}/job-manager/process`, memoryProcessPayload);
    }
}