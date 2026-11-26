

// export class wellListData {
//     $id: any
//     apiNumber: null
//     isAddedToDashboard: boolean = false;
//     archived: false
//     asaMode: number
//     asaPendingSessionCount: number
//     asaSessionCount: number
//     asaStatusEnum: number
//     autoCalcPosition: true
//     azimuth: string
//     bTotal: number
//     btDipQcLimit: number
//     btQcLimit: number
//     calculatedTimeOffset: string
//     cartesianCordUnitSet: string
//     cartesianCordsUnitOption: number
//     comments: string
//     company: string
//     coordinateSystem: string
//     country: string
//     createdBy: string
//     createdTime: string
//     customer: string
//     declination: number
//     deleted: boolean
//     dip: number
//     dipQcLimit: number
//     district: string
//     easting: number
//     elevation: number
//     errors: string
//     ewDeparture: number
//     exportTemplateId: string
//     fieldName: string
//     filterIndex: number
//     gTotal: number
//     geodeticScaleFactorEnum: number
//     geodeticScaleFactorValue: string
//     gridConvergence: number
//     gtQcLimit: number
//     highAzimuthQcLimit: number
//     id: string
//     importADIServer: string
//     importTemplateId: string
//     inclination: string
//     insiteWellId: string
//     ipAddress: any
//     isEnableStaticQc: boolean
//     isForceUpdateHypercubeBGS: boolean
//     isMFMIFR1ValidationFailed: boolean
//     jobNumber: any
//     lastEditedBy: string
//     lastEditedTime: string
//     lastSurveyDepth: string
//     lastSurveyTaken: string
//     latitude: number
//     locked: boolean
//     lockedBy: string
//     longitude: number
//     lowAzimuthQcLimit: number
//     magDataSource: string
//     magDip: number
//     magFieldStrength: number
//     magneticCalcDate: string
//     magneticModel: string
//     mappedAppUsers: string
//     measuredDepth: number
//     mergeRequired: string
//     mfmifR1ValidationFailedErrorMessage: string
//     name: string
//     newSurveysCount: string
//     northReference: number
//     northing: number
//     nsDeparture: number
//     odisseusToolCodeSections: any
//     originalInsiteWellId: any
//     overrideGeodeticScaleFactor: boolean
//     pendingRunNotification: string
//     processingStatus: string
//     projectionCentralMeridian: number
//     projectionDescription: string
//     projectionGridSystem: string
//     projectionGroup: string
//     projectionMethod: string
//     projectionReference: string
//     rangingDeterminations: any
//     region: string
//     resetTime: string
//     rig: string
//     rigStaleNotification: string
//     rigType: number
//     roc: string
//     runs: any
//     runsFilters: any
//     selectedLocalExportTemplate: string
//     selectedLocalImportTemplate: string
//     selectedRunFilter: string
//     sigmaValue: number
//     sinceLastSurveyTime: string
//     skipPreview: string
//     state: number
//     stateChanged: boolean
//     status: WellStatusEnum
//     timeOffset: string
//     timeOffsetInterval: number
//     timeZone: any
//     toolface: number
//     tvd: number
//     unitSet: any
//     unitSystem: number
//     uom: any
//     waitingObservatoryNotification: string
//     waypoints: any
//     wellType: number
//     wgsLatitude: any
//     wgsLongitude: any
//     updateLastSearchResult : boolean
// }
export class wellListData {
  wellName: string
  roc: string
  lockStatus: string
  lockedBy: string
  updateLastSearchResult: boolean
  getArchived: boolean

}