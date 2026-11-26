import { HttpClient, HttpErrorResponse, HttpHeaders } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable, of, throwError } from "rxjs";
import { map, tap, catchError } from "rxjs/operators";
import { environment } from "../../environments/environment";
import * as pako from 'pako';
import { ImportSurveyResult } from "../models/importSurveyResult";
import { wellListData } from "../models/wellList";
import { CalcMagValues } from "../models/CalcMagValues";
import { Coordinates } from "../models/Coordinates";
import { SignalRService } from "./signalr.service";
import { BasicCoordInput } from "../models/BasicCoordInput";
import { Solution } from "../models/Solutions";
import { SaveUndoPayload } from "../models/SaveUndoPayload";
import { Waypoint } from "../models/Waypoint";
import { ExternalWebRequest } from "../models/Waypoint/ExternalWebRequest ";
import { UnitsHandlingService } from "./units-handling.service";
import { EquationUnit } from "../models/EquationUnit";
import { ResultObject } from "../models/ResultObject";
import { BulkEquationUnit } from "../interface/BulkEquationUnit";
import { PotentialSurvey } from "../models/PotentialSurvey";
import { IfsProcessRequest, IfsSubmitSurveysRequest, IfsSubmitUploadRowsRequest } from "../models/Ifs/IfsModels";

@Injectable({
  providedIn: 'root'
})
export class CommunicationService {


  private serverURl: string;
  constructor(private _http: HttpClient,
    private _signalRService: SignalRService,
    private _unithandlerservice: UnitsHandlingService
  ) {
    this.checkLocalServerStatus()
  }

  public checkLocalServerStatus() {
    this._signalRService.isLocalServerConnected$.subscribe(data => {
      if (data) {
        this.serverURl = environment.localServer
      }
      else {
        this.serverURl = environment.baseUrl;
      }
    })
  }

  // public getSampleData(): Observable<any>{
  //   return this._http.get('data.json')
  // }

  public getThirdPartyWell(wellId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/Wells/getthirdpartywellforuser/${wellId}`);
  }

  public getExternalUserWellList(): Observable<any> {
    return this._http.get(`${environment.baseUrl}/Wells/getthirdpartyallwellsforuser?${new Date().valueOf()}`);
  }

  public getThirdPartyIfsResult(wellId: string, runId?: string): Observable<any> {
    let url = `${environment.baseUrl}/Wells/getthirdpartyifsresult/${wellId}`;
    if (runId) {
      url += `?runId=${runId}`;
    }
    return this._http.get(url);
  }

  public parseThirdPartyIfsSurveys(wellId: string, file: File, sessionId?: string): Observable<any> {
    const formData = new FormData();
    formData.append(file.name, file);
    let url = `${environment.baseUrl}/SurveyImporter/ParseIfsSurveys/${wellId}`;
    if (sessionId) {
      url += `?sessionId=${sessionId}`;
    }
    return this._http.post<any>(url, formData);
  }

  public processSurveys(wellid: string, body: Object): Observable<any> {
    return this._http.post(`${environment.baseUrl}/SurveyImporter/ProcessSurvey/${wellid}`, body)
  }

  public processRawSurveys(processingPayload: any): Observable<any> {
    return this._http.post(`${environment.baseUrl}/ProcessSurveys/ProcessRawSurveys/`, processingPayload)
  }

  public resetToOriginalsSurveys(processingPayload: any): Observable<any> {
    return this._http.post(`${environment.baseUrl}/ProcessSurveys/RestoreCorrectedSurveys/`, processingPayload)
  }


  public submitSurveys(wellid: string, surveyResult: ImportSurveyResult): Observable<any> {
    return this._http.post(`${environment.baseUrl}/SurveyImporter/ThirdPartySubmitSurveys/${wellid}`, surveyResult)
  }

  // public arseImportSurveysFromExcel(wellid: string, surveyResult: ImportSurveyResult): Observable<any> {
  //   return this._http.post(`${environment.baseUrl}/SurveyImporter/ParseImportSurveysFromExcel/${wellid}`, surveyResult)
  // }


  public parseImportSurveysFromExcel(formData): Observable<any> {
    return this._http.post<any>(environment.baseUrl + '/SurveyImporter/ProcessSurvey', formData)
  }

  public submitParseImportSurveysFromExcel(wellWithSurveys: any): Observable<any> {
    return this._http.post<any>(environment.baseUrl + '/ProcessSurveys/ImportAndProcessRawSurveys', wellWithSurveys)
  }

  public submitImportSurveysFromFile(wellWithSurveys: any): Observable<any> {
    return this._http.post<any>(environment.baseUrl + '/SurveyImporter/ImportSurveysFromMRDFile', wellWithSurveys)
  }
  public submitPlanSurveys(wellWithSurveys: any): Observable<any> {
    return this._http.post<any>(environment.baseUrl + '/SurveyImporter/ImportPlanSurveys', wellWithSurveys)
  }

  public submitSurveysFromGrid(wellWithSurveys: any): Observable<any> {
    return this._http.post<any>(environment.baseUrl + '/ProcessSurveys/ImportSurveysFromGrid', wellWithSurveys)
  }

  // public processSurvey(wellid: string): Observable<any> {
  //   return this._http.post(`${environment.baseUrl}/SurveyImporter/ProcessSurvey/${wellid}`)
  // }


  // get10SurveyData() {
  //   const headers = new HttpHeaders({ 'Accept-Encoding': 'gzip' }); // tell the server to compress the response using gzip    
  //   return this._http.get('well10Surveys.json.gz', { headers, responseType: 'arraybuffer' })
  // }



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


  // Internal User

  public getInternalUsersWellList(wellList: wellListData): Observable<any> {
    return this._http.post(environment.baseUrl + '/wellsforclient', wellList);
  }

  public getCompressedWell(id: any) {
    return this._http.get(`${environment.baseUrl}/wells/compressed/${id}`)
  }

  public postAdmin(enpoint, payload): Observable<any> {
    return this._http.post(environment.baseUrl + enpoint, payload)
  }

  public updateAdmin(endpoint, payload): Observable<any> {
    return this._http.put(environment.baseUrl + endpoint, payload);
  }

  public getAdminData(endpoint): Observable<any> {
    return this._http.get(environment.baseUrl + endpoint);
  }

  public getServerHealthSatus(): Observable<any> {
    return this._http.get(environment.baseUrl + '/Health/gethealth');
  }

  public deleteAdmin(endpoint, id): Observable<any> {
    return this._http.delete(`${environment.baseUrl}${endpoint}/${id}`);
  }

  public postQuery(enpoint, payload): Observable<any> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json-patch+json'
      })
    };

    return this._http.post(environment.baseUrl + enpoint, payload, httpOptions)
  }

  public getRegionList(): Observable<any> {
    return this._http.get('json/RegionList.json')
  }

  public getGridCoorSysList(): Observable<any> {
    return this._http.get('json/GridCoordSystemList.json')
  }

  public getCoordSysData(zoneId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/CoordSys/GetZoneData/${zoneId}`);
  }
  public calculateMagValues(calcMagValues: CalcMagValues): Observable<any> {
    return this._http.post(`${environment.baseUrl}/CoordSys/CalculateMagValues`, calcMagValues);
  }

  public getTimezoneList(): Observable<any> {
    return this._http.get('json/Timezone.json');
  }
  
  //  public getMagneticModel(): Observable<any>{
  //    return this._http.get(`${environment.baseUrl}/CoordSys/GetMagneticModelsNames`);
  //  }

  public getNewMagneticModelData(): Observable<any> {
    return this._http.get('json/GetMagneticModelsValues.json');
  }

  public getGridCoorSysGroupOrRegion(): Observable<any> {
    return this._http.get('json/GridCoordSysRegionOrGroup.json')
  }

  public saveWell(formData): Observable<any> {
    return this._http.post<any>(environment.baseUrl + '/wells/save/compress', formData)
  }

  public uploadWell(formData): Observable<any> {
    return this._http.post<any>(environment.baseUrl + '/wells/UploadWell', formData)
  }


  public updateWell(formData): Observable<any> {
    return this._http.post<any>(environment.baseUrl + '/wells/UpdateWell', formData)
  }

  public deleteWell(wellId): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/wells/delete/${wellId}`);
  }


  public copyWell(id: string) {
    return this._http.get(`${environment.baseUrl}/wells/copy/${id}`)
  }

  public lockWell(id: string) {
    return this._http.get(`${environment.baseUrl}/wells/lock/${id}`)
  }

  public unlockWell(id: string) {
    return this._http.get(`${environment.baseUrl}/wells/unlock/${id}`)
  }

  public getTemplateWellInformation(enumType: number) {
    return this._http.get(`${environment.baseUrl}/exportimporttemplate/gettemplatewellinformation/${enumType}`)
  }

  public getTemplateDisplayInformation(enumType: number) {
    return this._http.get(`${environment.baseUrl}/exportimporttemplate/gettemplatedisplayinformation/${enumType}`)
  }

  public getAll3MWDUsers() {
    return this._http.get(`${environment.baseUrl}/user/getall3mwdusers`)
  }

  public associate3mwduser(wellId: string, userId: Array<any>) {
    return this._http.post(`${environment.baseUrl}/wells/associatewellFor3mwduser/users/${wellId}`, userId)
  }


  public remove3mwduser(wellId: string, userId: Array<any>) {
    return this._http.post(`${environment.baseUrl}/wells/DeleteWellAssociationFor3MWDUser/deleteusers/${wellId}`, userId)
  }

  public getVersion() {
    return this._http.get(`${environment.baseUrl}/serverversion`)
  }

  public getCorrectedSurveysHeaders() {
    return this._http.get('json/CorrectedSurveyGrid.json');
  }

  public AddMagneticModel(formData: FormData): Observable<any> {
    return this._http.post(`${environment.baseUrl}/CoordSys/AddMagneticModel`, formData);
  }

  public getCoordinatesData(coordinates: Coordinates): Observable<any> {
    return this._http.post(`${environment.baseUrl}/CoordSys/getCoordinates`, coordinates);
  }

  public getHeaderForUploadSurveyFromFile() {
    return this._http.get('json/upload-survey-from-file.json')
  }

  public getOriginalsSurveysHeaders() {
    return this._http.get('json/OriginalsHeadersNames.json')
  }

  public getMFMWaypoints() {
    return this._http.get('json/MFMWaypoints.json')
  }

  public getIFR1Waypoints() {
    return this._http.get('json/IFR1Waypoints.json')
  }

  public getImportWaypoints() {
    return this._http.get('json/ImportWaypoint.json')
  }

  public getWellSelectorHeaders() {
    return this._http.get('json/WellSelectorsHeaders.json')
  }

  public getRunsHeaders() {
    return this._http.get('json/RunsHeaders.json')
  }

  public getSolutionsHeaders() {
    return this._http.get('json/SolutionsHeaders.json')
  }

  public getUnitName() {
    return this._http.get('json/unitSets.json')
  }

  public getObservatoryDataList() {
    return this._http.get(`${environment.baseUrl}/observatorystations`)
  }

  public getBgsStartAndEndObservatoryReadingDate(stationId: any) {
    return this._http.get(`${environment.baseUrl}/GetBgsStartAndEndObservatoryReadingDate/${stationId}`)
  }

  public getBgsObservatoryStationWithoutReadings(stationId: any) {
    return this._http.get(`${environment.baseUrl}/observatorystations/station/${stationId}`);
  }

  public getBgsFirstObservatoryReadingDate(stationId: any) {
    return this._http.get(`${environment.baseUrl}/observatorystation/${stationId}`);
  }

  public getBgsObservatoryReadings(payload: any) {
    return this._http.post(`${environment.baseUrl}/observatorystations`, payload)
  }

  public getObservatoryStations(endpoint): Observable<any> {
    return this._http.get(environment.baseUrl + endpoint);
  }

  public getFirstAndLastValue(stationId: any) {
    return this._http.get(`${environment.baseUrl}/observatorystation/GetFirstAndLastValue/${stationId}`);
  }

  public getCurrentObservatoryStationDate(stationId: any) {
    return this._http.get(`${environment.baseUrl}/observatorystation/GetCurrentObservatoryStationDate/${stationId}`);
  }

  public getFirstObservatoryReadingDate(stationId: any) {
    return this._http.get(`${environment.baseUrl}/observatorystation/GetFirstObservatoryReadingDate/${stationId}`);
  }

  public getMagneticModelsInfo() {
    return this._http.get(`${environment.baseUrl}/CoordSys/GetMagneticModelsInfo`)
  }

  public getWBData(file) {
    return this._http.get(`json/WorkBench/${file}.json`);
  }

  public getWorkbenchData(service: string, payload: any) {
    return this._http.post(`${environment.baseUrl}/WorkBench/ProcessWorkBenchView/${service}`, payload)
  }

  public getWorkbenchPlanData(service: string, payload: any) {
    return this._http.post(`${environment.baseUrl}/WorkBench/OpenWorkBenchViewForPlanSurvey/${service}`, payload)
  }
  public getAdminHeaders(file) {
    return this._http.get(`json/Admin/${file}.json`);
  }

  public getMagneticModels() {
    return this._http.get('json/magneticModels.json');
  }

  public getDynamicQCParametersdata() {
    return this._http.get(`json/DynamicQCParameter.json`)
  }

  public getASAEquationsData() {
    return this._http.get(`json/ASAEquationsData.json`)
  }

  public getWorkbenchInputProcess(query: string, payload) {
    return this._http.post(`${environment.baseUrl}/WorkBench/ProcessSurveysFromWorkbench`, payload);
  }

  GetLogs(time, logType): Observable<any> {
    const query = logType + "| where timestamp >= ago( " + time + 'h) | limit 4000'
    const base64Query = btoa(query);
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
    });
    return this._http.post(`${environment.baseUrl}/GetLogs`, JSON.stringify(base64Query), { headers })

  }


  public getCacheWellList() {
    return this._http.get(`${environment.baseUrl}/GetCacheItem`)
  }

  public clearWellListCache() {
    return this._http.get(`${environment.baseUrl}/ClearCache`)
  }

  public deleteWellsFromCache(wellList: Array<any>) {
    return this._http.post(`${environment.baseUrl}/DeleteCache`, wellList)
  }

  public getMetaData(wellid, ifsSessionId?: string) {
    let url = `${environment.baseUrl}/customerreportmetadata/${wellid}`;
    if (ifsSessionId) {
      url += `?ifsSessionId=${encodeURIComponent(ifsSessionId)}`;
    }
    return this._http.get(url)
  }

  public downloadCustomerReport(wellId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/customerreport/Report/download/${wellId}`);
  }

  public processMetaData(wellId: string): Observable<any> {
    return this._http.post(`${environment.baseUrl}/customerreport/processmetadata/${wellId}`, {});
  }

  public getChartConfiguration(filename) {
    return this._http.get(`json/charts/${filename}.json`)
  }

  public getAxisConfiguration() {
    return this._http.get('json/charts/DefaultAxisConfiguration.json');
  }

  // IFS JSON configurations
  public getIfsChartList() {
    return this._http.get('json/ifs/IfsChartList.json');
  }

  public getIfsChartSeriesConfig() {
    return this._http.get('json/ifs/IfsChartSeriesConfig.json');
  }

  public getIfsResultsHeaders() {
    return this._http.get('json/ifs/IfsResultsHeaders.json');
  }

  public AddToolCode(payload, file: any,): Observable<any> {
    return this._http.post(`${environment.baseUrl}/toolCodes/file/`, file, payload);
  }

  public GetallToolCodes(): Observable<any> {
    return this._http.get(`${environment.baseUrl}/toolCodes/toolcodefile/`);
  }

  public uploadToolCode(file: any,): Observable<any> {
    return this._http.put(`${environment.baseUrl}/toolCodes/{fileid}/`, file);
  }

  public getAllToolCode(): Observable<any> {
    return this._http.get(`${environment.baseUrl}/toolCodes/toolcodefile/`);
  }

  public DownloadToolCode(Id: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/toolCodes/file/download/${Id}`);
  }

  // Webhook / Erdos ToolHub integration admin
  public getAllWebhookProviders(): Observable<any> {
    return this._http.get(`${environment.baseUrl}/WebhookAdmin/GetAllProviders`);
  }

  public saveWebhookProvider(provider: any): Observable<any> {
    return this._http.post(`${environment.baseUrl}/WebhookAdmin/SaveProvider`, provider);
  }

  public deleteWebhookProvider(id: string): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/WebhookAdmin/DeleteProvider?id=${id}`);
  }

  public getProviderWells(providerId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/WebhookAdmin/GetProviderWells?providerId=${providerId}`);
  }

  public getWebhookWellMappings(providerId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/WebhookAdmin/GetWellMappings?providerId=${providerId}`);
  }

  public saveWebhookWellMapping(mapping: any): Observable<any> {
    return this._http.post(`${environment.baseUrl}/WebhookAdmin/SaveWellMapping`, mapping);
  }

  public deleteWebhookWellMapping(id: string): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/WebhookAdmin/DeleteWellMapping?id=${id}`);
  }

  public reconcileWebhookProvider(providerId: string, sinceUtc: string, wellMappingId: string | null = null): Observable<any> {
    return this._http.post(`${environment.baseUrl}/WebhookAdmin/ReconcileProvider`, { providerId, sinceUtc, wellMappingId });
  }

  public getWebhookEventsByProvider(providerId: string, status: string | null = null, take: number = 100): Observable<any> {
    const statusParam = status ? `&status=${status}` : '';
    return this._http.get(`${environment.baseUrl}/WebhookAdmin/GetEventsByProvider?providerId=${providerId}&take=${take}${statusParam}`);
  }

  public DeleteToolCode(Id: string): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/toolCodes/file/${Id}`);
  }

  public getParamsData(payload: any): Observable<any> {
    return this._http.post(`${environment.baseUrl}/OdisseusToolCode/GetToolCodeParams`, payload);
  }

  public getToolCodeParmsById(toolCodeId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/toolCodes/toolcodeParam/${toolCodeId}`);
  }

  submitQuery(payload) {
    const headers = new HttpHeaders({ 'Accept-Encoding': 'gzip' }); // tell the server to compress the response using gzip    
    return this._http.post(`${environment.baseUrl}/wells/ExecuteQuery/`, payload, { headers });
  }

  public getQueryHeaders() {
    return this._http.get('json/Admin/queryHeaders.json')
  }

  public getDynamicQCParameters() {
    return this._http.get('json/DynamicQCParameter.json')
  }

  public DeleteAsaRule(Id: string): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/asa/globalrule/${Id}`);
  }

  public GetMandatoryRules(): Observable<any> {
    return this._http.get(`${environment.baseUrl}/asa/globalmandatoryrules`);
  }

  public deletePreConRule(Id: string): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/asa/globalruleprecondition/${Id}`);
  }

  public uploadCustomerReportTemplate(payload: any, type: string) {
    return this._http.put(`${environment.baseUrl}/customerreport/{wellid}/${type}`, payload);
  }

  public addtemplate(payload: any) {
    return this._http.put(`${environment.baseUrl}/customerreport/template`, payload);
  }


  public updatedObs(payload: any) {
    return this._http.post(`${environment.baseUrl}/observatorystations/gap/`, payload);
  }

  public addHyperCube(payload: any) {
    return this._http.post(`${environment.baseUrl}/BgsHyperCube/AddHyperCubeWebSite/`, payload);
  }


  public onAddUser(payload: any) {
    return this._http.post(`${environment.baseUrl}/adminusermanagement/addadminuser/`, payload);
  }

  public onRemoveUser(payload: any) {
    return this._http.post(`${environment.baseUrl}/adminusermanagement/removeadminuser/`, payload);
  }


  public getRuleSetModalHeaders() {
    return this._http.get('json/rulesetModalHeader.json')
  }

  public getDefaultTemplate() {
    return this._http.get('json/charts/AxisConfigurations.json')
  }

  public getCorrectedSurveyFormats(): Observable<any> {
    return this._http.get('json/CorrectedSurveyFormats.json')
  }

  public getWellSelectorFormats(): Observable<any> {
    return this._http.get('json/WellSelectorFormats.json');
  }

  public getRunFormats(): Observable<any> {
    return this._http.get('json/RunFormats.json')
  }

  public getSolutionFormats(): Observable<any> {
    return this._http.get('json/SolutionFormats.json')
  }

  public getDerivedSurveyFormat(): Observable<any> {
    return this._http.get('json/DerivedSurveyValuesFormats.json');
  }

  public getIsExpressionValid(expression: string): Observable<any> {
    const encodedExpression = encodeURIComponent(expression);
    return this._http.get(`${environment.baseUrl}/admin/GetExpressionIsValid?expression=${encodedExpression}`);
  }

  public getExportImportTemplateFromUI(ExportImportTemplateId: string) {
    return this._http.get(`${environment.baseUrl}/ExportImportTemplate/GetExportImportTemplateFromUI/${ExportImportTemplateId}`);
  }

  public ProcessCorrectedSurveys(processingPayload: any) {
    return this._http.post(`${environment.baseUrl}/ProcessSurveys/ProcessCorrectedSurveys/`, processingPayload);
  }

  public importRawSurveySkipPreview(processingPayload: any) {
    return this._http.post(`${environment.baseUrl}/ProcessSurveys/ImportRawSurveysSkipPreview/`, processingPayload);
  }

  public processSurveyTypeChange(processingPayload: any) {
    return this._http.post(`${environment.baseUrl}/ProcessSurveys/ProcessSurveyTypeChange/`, processingPayload);
  }

  public getMasterTemplates() {
    return this._http.get(`${environment.baseUrl}/customerreport/masterTemplates`);
  }

  public getSubReportTemplates() {
    return this._http.get(`${environment.baseUrl}/customerreport/subreporttemplates`);
  }

  public getChartsettingsTemplate(payload) {
    return this._http.post(`${environment.baseUrl}/customerreportreporttemplatewebclient/getcharts`, payload);
  }

  public getImagesForTemplates(Id: string, wellId: any): Observable<any> {
    return this._http.post(`${environment.baseUrl}/customerreporttemplatewebclient/images/${wellId}`, Id);
  }

  public getGenerateReportTemplates(payload, templateId, wellId): Observable<any> {
    return this._http.post(`${environment.baseUrl}/customerreportmasterwebclient/${templateId}/${wellId}`, payload);
  }


  public generateReportImage(wellId: any, formData: any, image: string) {
    return this._http.put(`${environment.baseUrl}/customerreport/${wellId}/${image}`, formData);
  }

  //Plan
  public getPlanHeaders() {
    return this._http.get('json/PlanHeaderNames.json')
  }

  public getGenerateBillingReportTemplates(payload) {
    return this._http.post(`${environment.baseUrl}/billings`, payload);
  }


  public getObservatoryConfiguration() {
    return this._http.get('assets/json/charts/Observatory.json');
  }

  public getObservatoryReadings(payload: any) {
    return this._http.post(`${environment.baseUrl}/observatorystations/GetObservatoryReadings`, payload)
  }

  public calculateMagneticParameters(advancedCoordInput: any): Observable<any> {
    return this._http.post(`${environment.baseUrl}/CoordSys/CalculateMagneticParameters`, advancedCoordInput);
  }

  public getCoordinate2D(basicCoordInput: BasicCoordInput): Observable<any> {
    return this._http.post(`${environment.baseUrl}/CoordSys/GetCoordinate2D`, basicCoordInput);
  }

  public rigTimeOffset(timeoffset: string, flag: boolean): any {
    return this._http.get(`${environment.baseUrl}/wells/RigTimeOffsetForSolution/${timeoffset}/${flag}`)
  }

  public simulateRules(payload): Observable<any> {
    return this._http.post(`${environment.baseUrl}/asa/GetSimulatedSurveys`, payload);
  }

  public getFormatTypeProperties() {
    return this._http.get('json/FormatTypeProperties.json')
  }

  public enableOrDisableRawSurveys(processingPayload: any) {
    return this._http.post(`${environment.baseUrl}/ProcessSurveys/EnableOrDisableRawSurvey/`, processingPayload);
  }
  public SaveBackupWell(saveUndoPayload: SaveUndoPayload) {
    return this._http.post(`${environment.baseUrl}/WellBackup/SaveWellForBackup/`, saveUndoPayload);
  }

  public GetAllWellBackups() {
    return this._http.get(`${environment.baseUrl}/WellBackup/GetAllWellBackups`);
  }
  public GetWellBackupDetails(wellId: any) {
    return this._http.get(`${environment.baseUrl}/WellBackup/GetWellBackupDetails/${wellId}`);
  }
  public SaveBackupWellToMain(detailId: any, wellId: any) {
    return this._http.delete(`${environment.baseUrl}/WellBackup/SaveBackupWellToMain?detailId=${detailId}&wellId=${wellId}`)
  }
  public GetArchiveWellList() {
    return this._http.get(`${environment.baseUrl}/archive/GetArchiveWellList`);
  }
  public GetArchiveWellCount() {
    return this._http.get(`${environment.baseUrl}/archive/GetArchiveWellCount`);
  }
  public SaveArchiveWell(wellId: string): Observable<any> {
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    const body = JSON.stringify(wellId);

    return this._http.post<any>(
      `${environment.baseUrl}/archive/SaveArchiveWellToMainDB`,
      body,
      { headers }
    );
  }



  public calculateMFMValues(waypoint: Waypoint) {
    return this._http.post(`${environment.baseUrl}/CoordSys/CalculateMFMValues`, waypoint);
  }

  public calculateGridConvergence(waypoint: Waypoint) {
    return this._http.post(`${environment.baseUrl}/CoordSys/CalculateGridConvergence`, waypoint);
  }

  public getHypercubeWebSites(showActiveOnly: boolean) {
    return this._http.get(`${environment.baseUrl}/BgsHyperCube/GetHyperCubeWebSites/${showActiveOnly}`)
  }

  public getWaypointsFileNamesFromWebsite(websiteId: string) {
    return this._http.post(`${environment.baseUrl}/bgswaypoints/GetWaypointsFileNamesFromWebsite`, { WebsiteId: websiteId || null });
  }

  public getWaypointsFromWebsite(websiteId: string, fileName: string) {
    return this._http.post(`${environment.baseUrl}/bgswaypoints/GetWaypointsFromWebsite?fileName=${encodeURIComponent(fileName)}`, { WebsiteId: websiteId || null });
  }

  public getBGSQueryWebsite(): Observable<any> {
    return this._http.get('json/bgsQueryWebsite.json');
  }

  public getMultiWellIFR1Results(): Observable<any> {
    return this._http.get('json/MultiWellIfR1Results.json');
  }

  public getIFR1WellSelector(): Observable<any> {
    return this._http.get('json/multiIFR1WellSelector.json');
  }

  public getinputIFR1BackCalcResultViewHeader(): Observable<any> {
    return this._http.get('json/inputIFR1BackCalcResultViewHeader.json');
  }

  //Export Template Manager
  // public deleteExportImportTemplate(id: string): Observable<any> {
  //   return this._http.get(`${environment.baseUrl}/exportimporttemplate/deletetemplate/${id}`)
  // }

  public saveExportImportTemplate(payload): Observable<any> {
    return this._http.post(`${environment.baseUrl}/exportimporttemplate/SaveExportImportTemplateFromJson`, payload)
  }
  getTemplates(): Observable<any> {
    return this._http.get('/api/templates');
  }

  getServerTemplates(): Observable<any> {
    return this._http.get('/api/server-templates');
  }

  downloadServerTemplate(templateName: string): Observable<any> {
    return this._http.get(`/api/server-templates/${templateName}/download`, { responseType: 'blob' });
  }

  deleteServerTemplate(Id: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/exportimporttemplate/deletetemplate/${Id}`)
  }
  createExportTemplate(template: any): Observable<any> {
    return this._http.post('/api/export-templates', template);
  }

  public getAvailableColumnsForTemplate() {
    return this._http.get<any[]>('json/CorrectedSurveyGrid.json');
  }

  convertEquationToUnit(equationUnit: EquationUnit): Observable<ResultObject> {
    return this._http.post<ResultObject>(`${this.serverURl}/ASA/ConvertExpressionToUnit`, equationUnit);
  }

  convertRulesForUnitSystem(bulkEquationUnit: BulkEquationUnit): Observable<any> {
    return this._http.post(`${this.serverURl}/ASA/ConvertRulesForUnitSystem`, bulkEquationUnit);
  }

  public resetASASession(payload: any): Observable<any> {
    return this._http.post(`${environment.baseUrl}/asa/ResetASASession`, payload);
  }

  public ArchiveWell(wellId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/wells/archive/${wellId}`);
  }

  public UnArchiveWell(wellId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/wells/unarchive/${wellId}`);
  }

  public SyncWellsToArchive(wellId: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/archive/MoveWellFromOriginalToArchive?wellId=${wellId}`);
  }

  public queryInsiteWellList(serverIP?: string): Observable<any> {
    const url = serverIP
      ? `${this.serverURl}/queryinsite/welllist?ipAddress=${encodeURIComponent(serverIP)}`
      : `${this.serverURl}/queryinsite/welllist`;

    return this._http.get(url);
  }

  public connectToInsiteServer(ipAddress: string, username: string, password: string): Observable<any> {
    const url = `${this.serverURl}/queryinsite/servers/connect`;
    const payload = { ipAddress, username, password };
    return this._http.post(url, payload).pipe(
      tap(response => console.log('connectToInsiteServer - Response:', response)),
      catchError(error => {
        console.error('connectToInsiteServer - Error:', error);
        return throwError(() => error);
      })
    );
  }

  public getInsiteServerList(): Observable<any> {
    const url = `${this.serverURl}/queryinsite/servers/list`;
    return this._http.get(url);
  }

  public browseInsiteServersWithDomain(): Observable<any> {
    const url = `${this.serverURl}/queryinsite/servers/browse-with-domain`;
   
    return this._http.post(url, {}).pipe(
      tap(response => {
       
      }),
      catchError(error => {
       
        return throwError(() => error);
      })
    );
  }

  public selectInsiteServer(ipAddress: string): Observable<any> {
    return this._http.post(`${this.serverURl}/queryinsite/servers/select`, { ipAddress });
  }

  public validateInsiteServer(ipAddress: string): Observable<any> {
    const url = `${this.serverURl}/queryinsite/validate?ipAddress=${encodeURIComponent(ipAddress)}`;
    return this._http.get(url);
  }

  public getInsiteServerDetails(ipAddress: string): Observable<any> {
    return this._http.get(`${this.serverURl}/queryinsite/servers/${encodeURIComponent(ipAddress)}`);
  }

  public getWellSummary(wellName: string, ipAddress: string = ''): Observable<any> {
    const url = `${this.serverURl}/queryinsite/wellsummary?wellName=${encodeURIComponent(wellName)}&ipAddress=${encodeURIComponent(ipAddress)}`;
    return this._http.get(url);
  }

  public getInsiteRunsByWellId(wellId: string): Observable<any> {
    const url = `${this.serverURl}/queryinsite/runs?wellId=${encodeURIComponent(wellId)}`;
    return this._http.get(url);
  }

  public getSurveyHierarchy(wellId: string): Observable<any> {
    const url = `${this.serverURl}/queryinsite/survey-hierarchy?wellId=${encodeURIComponent(wellId)}`;
    return this._http.get(url);
  }

  public getSurveys(wellId: string, runNumber: string, record: string, description: string): Observable<PotentialSurvey[]> {
    const params = `wellId=${encodeURIComponent(wellId)}&runNumber=${encodeURIComponent(runNumber)}&record=${encodeURIComponent(record)}&description=${encodeURIComponent(description)}`;
    const url = `${this.serverURl}/queryinsite/GetSurveys?${params}`;
    return this._http.get<any>(url).pipe(
      map((response: any) => {
        if (response && response.Data) {
          // Decompress the byte array (base64 encoded)
          const binData = window.atob(response.Data);
          const decompressed = pako.inflate(binData, { to: 'string' });
          const rawData = JSON.parse(decompressed);

          // Deserialize and resolve circular references ($id and $ref)
          const surveys: PotentialSurvey[] = this.customDeserialize(rawData);

          return surveys;
        }
        return [];
      })
    );
  }

  private customDeserialize(obj: any, idMap = new Map()): any {
    // If the object is null, undefined, or not an object, return it as is
    if (obj === null || typeof obj !== 'object') {
      return obj;
    }

    // If the object has a $ref, return the previously deserialized object
    if (obj.$ref) {
      return idMap.get(obj.$ref);
    }

    // If the object has a $id, check if it is already deserialized
    if (obj.$id && idMap.has(obj.$id)) {
      return idMap.get(obj.$id);
    }

    // Create a new object or array based on the input object type
    const deserializedObj = Array.isArray(obj) ? [] : {};

    // Map the new object using its $id, if it exists
    if (obj.$id) {
      idMap.set(obj.$id, deserializedObj);
    }

    // Iterate over object keys to deserialize nested objects
    for (let key in obj) {
      if (obj.hasOwnProperty(key) && key !== '$id' && key !== '$ref') {
        // Recursively deserialize nested objects or arrays
        deserializedObj[key] = typeof obj[key] === 'object' && obj[key] !== null
          ? this.customDeserialize(obj[key], idMap) // Recursion for nested objects
          : obj[key]; // Direct copy for primitive values
      }
    }

    return deserializedObj;
  }

  // User State Management APIs
  public deleteUserState(email: string): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/UserState/DeleteUserState?email=${encodeURIComponent(email)}`);
  }

  public deleteWellState(email: string, wellId: string): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/UserState/DeleteWellState?email=${encodeURIComponent(email)}&wellId=${encodeURIComponent(wellId)}`);
  }

  public cleanupOldStates(email: string, daysOld: number): Observable<any> {
    return this._http.delete(`${environment.baseUrl}/UserState/CleanupOldStates?email=${encodeURIComponent(email)}&daysOld=${daysOld}`);
  }

  public getWellsWithState(email: string): Observable<any> {
    return this._http.get(`${environment.baseUrl}/UserState/GetWellsWithState?email=${encodeURIComponent(email)}`);
  }

  // IFS
  public ifsUploadAndProcess(file: File, wellId: string | null, runId: string | null, sessionId: string | null): Observable<ResultObject> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    formData.append('sessionId', sessionId || '');
    formData.append('runId', runId || '');
    formData.append('wellId', wellId || '');
    let url = `${environment.baseUrl}/Ifs/UploadAndProcessIfs`;

    return this._http.post<ResultObject>(url, formData);
  }

  public ifsGetResults(sessionId: string): Observable<ResultObject> {
    return this._http.get<ResultObject>(`${environment.baseUrl}/Ifs/GetIfsResults?sessionId=${sessionId}`);
  }

  public ifsGetSessionsByWell(wellId: string, runId?: string): Observable<ResultObject> {
    let url = `${environment.baseUrl}/Ifs/GetIfsSessionsByWell?wellId=${wellId}`;
    if (runId) {
      url += `&runId=${runId}`;
    }
    return this._http.get<ResultObject>(url);
  }

  public ifsGetStatusByWells(wellIds: string[]): Observable<ResultObject> {
    return this._http.post<ResultObject>(`${environment.baseUrl}/Ifs/GetIfsStatusByWells`, wellIds);
  }

  public ifsGetSessionConfig(wellId: string, runId: string): Observable<ResultObject> {
    const url = `${environment.baseUrl}/Ifs/GetIfsSessionConfig?wellId=${wellId}&runId=${runId}`;
    return this._http.get<ResultObject>(url);
  }

  public ifsUpdateSessionConfig(config: any): Observable<ResultObject> {
    return this._http.post<ResultObject>(`${environment.baseUrl}/Ifs/UpdateIfsSessionConfig`, config);
  }

  public ifsReprocessIfs(sessionId: string): Observable<ResultObject> {
    return this._http.post<ResultObject>(`${environment.baseUrl}/Ifs/ReprocessIfs?sessionId=${sessionId}`, null);
  }

  public ifsSetInputEnabled(updates: { Id: string; Enabled: boolean }[]): Observable<ResultObject> {
    return this._http.post<ResultObject>(
      `${environment.baseUrl}/Ifs/SetIfsInputEnabled`,
      updates);
  }

  public ifsDeleteInputs(inputId: string[]): Observable<ResultObject> {
    return this._http.post<ResultObject>(
      `${environment.baseUrl}/Ifs/DeleteIfsInput`,
      inputId);
  }

  public ifsProcessIfs(paylod:IfsProcessRequest):Observable<ResultObject>{
    return this._http.post<ResultObject>(`${environment.baseUrl}/Ifs/ProcessIfs`,paylod);
  }

  public ifsSubmitSurveys(request: IfsSubmitSurveysRequest): Observable<ResultObject> {
    return this._http.post<ResultObject>(`${environment.baseUrl}/Ifs/SubmitIfsSurveys`, request);
  }

  public ifsSubmitUploadRows(request: IfsSubmitUploadRowsRequest): Observable<ResultObject> {
    return this._http.post<ResultObject>(`${environment.baseUrl}/Ifs/SubmitIfsUploadRows`, request);
  }

  public ifsApproveSession(sessionId: string, isApproved: boolean, wellId: string): Observable<ResultObject> {
    return this._http.post<ResultObject>(`${environment.baseUrl}/Ifs/ApproveIfsSession?sessionId=${sessionId}&isApproved=${isApproved}&wellId=${wellId}`, null);
  }
}
