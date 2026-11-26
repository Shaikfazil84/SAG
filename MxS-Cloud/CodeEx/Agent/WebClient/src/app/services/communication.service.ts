import {Injectable } from '@angular/core';
import { HttpClient,  HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { throwError } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CommunicationService {

  constructor(private _http: HttpClient) {}



  public error(err: any) {
    console.warn(`ERROR(${err.code}): ${err.message}`);
  }

  public handleError(error: HttpErrorResponse) {
    let errorMessage = 'Unknown error!';
    if (error.error instanceof ErrorEvent) {
      // Client-side errors
      errorMessage = `Error: ${error.error.message}`;
    } else {
      // Server-side errors
      errorMessage = `Error Code: ${error.status}\nMessage: ${error.message}\nResponseError: ${error.error}`;
    }
    console.log(errorMessage);
    return throwError(errorMessage);
  }

  public getVersion(){
    return this._http.get(`${environment.baseUrl}/Version/GetVersion`)
  }

  public getAvailableServers(){
    return this._http.get(`${environment.baseUrl}/MxSAgent/GetAvailableservers`)
  }

  public sendAll(payload){
    return this._http.get(`${environment.baseUrl}/MxSAgent/SendAll`,payload)
  }

  public getAll(payload){
    return this._http.get(`${environment.baseUrl}/MxSAgent/GetAll`, payload)
  }

  public apply(payload){
    return this._http.post(`${environment.baseUrl}/MxSAgent/Apply`,payload)
  }

  public browseAudioFile(payload){
    return this._http.post(`${environment.baseUrl}/MxSAgent/BrowseAudioFile`,payload)
  }

  public getDefaultConfiguration(){
    return this._http.get(`${environment.baseUrl}/MxSAgent/GetDefaultConfigurations`)
  }

  public GetServerDetails(serverName){
    return this._http.get(`${environment.baseUrl}/MxSAgent/UpdateServer?ServerName=${serverName}`)
  }

  public getDirectory(){
    // let path = 'D:\\Work\\MXS_Cloud\\CodeEx\\Agent\\Sperry.MxS.Agent.Server\\Logs'
    let path = 'C:\\INSITE\\Bin\\Sperry.MxS.Agent\\Logs';
    let encodedPath = encodeURIComponent(path);
    console.log(encodedPath);
    return this._http.get(`${environment.baseUrl}/MxSAgent/OpenFolder?path=${encodeURIComponent(encodedPath)}`)
  }

  // public getLatestLogs(){
  //   // let path = 'D:\\Work\\MXS_Cloud\\CodeEx\\Agent\\Sperry.MxS.Agent.Server\\Logs'
  //   let path = 'C:\\Program Files (x86)\\Halliburton\\Sperry.MxS.Agent\\Logs';
  //   let encodedPath = encodeURIComponent(path);
  //   console.log(encodedPath);
  //   return this._http.get(`${environment.baseUrl}/MxSAgent/GetLatestLogs?path=${encodeURIComponent(encodedPath)}`)
  // }

  public playAudio(status:boolean){
    return this._http.get(`${environment.baseUrl}/MxSAgent/PlayAudio?playAudio=${status}`)
  }

  public checkWebAppVersion(){
    return this._http.get(`${environment.baseUrl}/MxSAgent/GetMxSWebApp`)
  }

  public getLogs(){
    return this._http.get(`${environment.baseUrl}/MxSAgent/GetLogs`)
  }

  // IFS Endpoints
  public getRecordNames(well: string, run: string){
    return this._http.get(`${environment.baseUrl}/Ifs/GetRecordNames?well=${encodeURIComponent(well)}&run=${encodeURIComponent(run)}`)
  }

  public getDescriptions(well: string, run: string, recordName: string){
    return this._http.get(`${environment.baseUrl}/Ifs/GetDescriptions?well=${encodeURIComponent(well)}&run=${encodeURIComponent(run)}&recordName=${encodeURIComponent(recordName)}`)
  }

  public getSagDescriptions(well: string, run: string){
    return this._http.get(`${environment.baseUrl}/MxSAgent/GetSagDescriptions?well=${encodeURIComponent(well)}&run=${encodeURIComponent(run)}`)
  }

  public getVariableNames(well: string, run: string, recordName: string, description: string){
    return this._http.get(`${environment.baseUrl}/Ifs/GetVariableNames?well=${encodeURIComponent(well)}&run=${encodeURIComponent(run)}&recordName=${encodeURIComponent(recordName)}&description=${encodeURIComponent(description)}`)
  }

  public getIfsRecords(well: string, run: string){
    return this._http.get(`${environment.baseUrl}/Ifs/GetIfsRecords?well=${encodeURIComponent(well)}&run=${encodeURIComponent(run)}`)
  }

  public submitIfs(well: string, run: string, recordName: string, description: string){
    return this._http.post(`${environment.baseUrl}/Ifs/SubmitIfs?well=${encodeURIComponent(well)}&run=${encodeURIComponent(run)}&recordName=${encodeURIComponent(recordName)}&description=${encodeURIComponent(description)}`, {})
  }

}
