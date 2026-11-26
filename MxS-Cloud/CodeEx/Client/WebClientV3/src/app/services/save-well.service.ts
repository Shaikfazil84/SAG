import { DatePipe } from "@angular/common";
import { ChangeInfo, ChangeType } from "../models/ChangeInfo";
import { Injectable } from "@angular/core";
import { Well } from "../models/Well";
import { SaveWellPayload } from "../models/SaveWellPayload";
import * as pako from 'pako';
import * as _ from 'lodash';
import { isObject } from "@okta/okta-auth-js";
import { propertyNameHelper } from "../utilities/propertyNameHelper";
import { WellUpdates } from "../models/WellUpdates";

// Helper function to format dates in UTC without timezone conversion
function formatUTC(date: Date, formatStr: string): string {
  // Manually format UTC components to avoid date-fns applying local timezone
  const year = date.getUTCFullYear();
  const month = String(date.getUTCMonth() + 1).padStart(2, '0');
  const day = String(date.getUTCDate()).padStart(2, '0');
  const hours = String(date.getUTCHours()).padStart(2, '0');
  const minutes = String(date.getUTCMinutes()).padStart(2, '0');
  const seconds = String(date.getUTCSeconds()).padStart(2, '0');
  const milliseconds = String(date.getUTCMilliseconds()).padStart(3, '0');
  
  // Return in "MM-dd-yyyy HH:mm:ss.SSS" format
  return `${month}-${day}-${year} ${hours}:${minutes}:${seconds}.${milliseconds}`;
}

import { ObjectMapper } from "../utilities/objectMapper";
import { UpdateWellPayload } from "../models/UpdateWellPayload";
import { authService } from "./auth.service";

@Injectable({
  providedIn: 'root',
})
export class SaveWellService {

  constructor(private authService : authService) { }

  public getSaveWellPayload(wellToSave: Well, isAddWell: boolean = false): SaveWellPayload {
    let jsonString: string = this.stringifyWithCircularReferences(wellToSave, true, isAddWell);
    let zipped = pako.gzip(jsonString);

    let saveWellPayload: SaveWellPayload = new SaveWellPayload();
    saveWellPayload.CompressedWell = Array.from(zipped);
    saveWellPayload.InsiteWellId = wellToSave.InsiteWellId;
    saveWellPayload.LockedBy = wellToSave.LockedBy;
    saveWellPayload.WellId = wellToSave.Id;
    return saveWellPayload;
  }

  public getUpdateWellPayload(sacredWell: Well, updatedWell: Well, isCheckCompleteWell: boolean = true): UpdateWellPayload {

   const existingData = ObjectMapper.GetWellForSave(sacredWell);
    const newData = ObjectMapper.GetWellForSave(updatedWell);
    const changes: ChangeInfo[] = this.getJsonChanges(existingData, newData, isCheckCompleteWell);
    let wellUpdates: WellUpdates = new WellUpdates();

    const entitiesToUpdate: ChangeInfo[] = [];
    for (const changeInfo of changes.values()) {
      if (changeInfo.changeType === ChangeType.Delete) {
        wellUpdates.entitiesToDelete.push(changeInfo);
      }
      else if (changeInfo.changeType === ChangeType.Add) {
        wellUpdates.entitiesToAdd.push(changeInfo);
      }
      else {
        entitiesToUpdate.push(changeInfo)
      }
    }

    wellUpdates.updateQuerys = this.getSQLUpdateQueries(entitiesToUpdate);
    const changesJsonString: string = JSON.stringify(wellUpdates);
    const zipped = pako.gzip(changesJsonString);

    const updateWellPayload: UpdateWellPayload = new UpdateWellPayload(updatedWell.Id, updatedWell.InsiteWellId, updatedWell.LockedBy, Array.from(zipped))

    return updateWellPayload;
  }

  private getJsonChanges(existingData: any, newData: any, isCheckCompleteWell: boolean): ChangeInfo[] {
    const changes: ChangeInfo[] = [];
    this.compareJsonObjects(existingData, newData, "Well", changes, isCheckCompleteWell);
    return changes;
  }

  private compareJsonObjects(existingData: any, newData: any, currentPath: string, changes: ChangeInfo[], isCheckCompleteWell: boolean, checkId: boolean = false): void {
    if (checkId) {
      const existingDataId: string = existingData['Id'];
      const newDataId: string = newData['Id'];

      if (existingDataId !== newDataId) {
        changes.push(new ChangeInfo(this.getLastSegment(currentPath), ChangeType.Delete, JSON.stringify(existingData), "", existingDataId));
        changes.push(new ChangeInfo(this.getLastSegment(currentPath), ChangeType.Add, "", JSON.stringify(newData), newDataId));
        return;
      }
    }

    // Detect nested object Id changes even when checkId=false.
    // This handles entities like CorrectedSurvey whose Id can change after
    // server-side operations (reset-to-originals, reprocess, enable/disable).
    // Without this, property-by-property UPDATEs target WHERE Id=<newId> which
    // doesn't exist in the DB, causing child entity INSERTs (e.g. CorrectedSurveyValues)
    // to fail with FK constraint violations.
    if (!checkId && isCheckCompleteWell
        && existingData?.['Id'] && newData?.['Id']
        && existingData['Id'] !== newData['Id']) {
      changes.push(new ChangeInfo(this.getLastSegment(currentPath), ChangeType.Delete, JSON.stringify(existingData), "", existingData['Id']));
      changes.push(new ChangeInfo(this.getLastSegment(currentPath), ChangeType.Add, "", JSON.stringify(newData), newData['Id']));
      return;
    }

    for (const propertyName in newData) {
      if (Object.prototype.hasOwnProperty.call(newData, propertyName)) {
        const value = newData[propertyName];
        //const ignoreProperties = ignorePropertiesHelper.ByProperty[currentPath.split('.').pop()];
        if (!(propertyName == 'State')) {
          const propertyPath = currentPath ? `${currentPath}.${propertyName}` : propertyName;

          if (existingData.hasOwnProperty(propertyName)) {
            const existingValue = existingData[propertyName];
            const newValue = value;
            if (isCheckCompleteWell && (existingValue == null || existingValue == undefined) && isObject(newValue)) {
              changes.push(new ChangeInfo(this.getLastSegment(propertyPath), ChangeType.Add, "", JSON.stringify(newValue), value['Id']));
            }
            else if (isCheckCompleteWell && isObject(existingValue) && (newValue === null || newValue == undefined)) {
              changes.push(new ChangeInfo(this.getLastSegment(propertyPath), ChangeType.Delete, JSON.stringify(existingValue), "", existingValue['Id']));
            }
            else if (!this.deepEquals(existingValue, newValue)) {
              if (isCheckCompleteWell && isObject(newValue) && isObject(existingValue)) {
                this.compareJsonObjects(existingValue, newValue, propertyPath, changes, true);
              }
              else if (isCheckCompleteWell && Array.isArray(newValue) && Array.isArray(existingValue)) {
                this.compareJsonArrays(existingValue, newValue, propertyPath, changes);
              }
              else if (newValue instanceof Date && (existingValue instanceof Date || existingValue === null)) { // Date
                const d1 = existingValue ? existingValue.toString() : null;
                const d2 = newValue.toString();
                if (d1 !== d2) {
                  changes.push(new ChangeInfo(propertyPath, ChangeType.Update, "", formatUTC(new Date(d2), "MM-dd-yyyy HH:mm:ss.SSS"), newData['Id']));
                }
              }
              else if (propertyName === 'LastEditedBy' && (newValue === null || newValue === "" || newValue === undefined)) { // LastEditedBy
                let userInfo = this.authService.userInfo
                changes.push(new ChangeInfo(propertyPath, ChangeType.Update, "", userInfo.email.toLowerCase(), newData['Id']));
              }
              else {
                if (newValue == null) {
                  changes.push(new ChangeInfo(propertyPath, ChangeType.Update, "", "", newData['Id']));
                }
                else {
                  changes.push(new ChangeInfo(propertyPath, ChangeType.Update, "", newValue.toString(), newData['Id']));
                }
              }
            }
          }
          // else {
          //   changes.push(new ChangeInfo(this.getLastSegment(propertyPath), ChangeType.Add, "", this.stringifyWithCircularReferences(value), value['Id']));
          // }
        }
      }
    }
  }

  private getLastSegment(path: string): string {
    return path.split('.').pop();
  }

  private deepEquals(existingValue: any, newValue: any): boolean {
    if ((existingValue == null || existingValue == undefined) && (newValue == null || newValue == undefined)) {
      return true;
    }
    return this.stringifyWithCircularReferences(existingValue) === this.stringifyWithCircularReferences(newValue);
  }

  private compareJsonArrays(arr1: any[], arr2: any[], currentPath: string, changes: ChangeInfo[]): void {
    const dict: { [id: string]: any } = {};

    arr2.forEach(item2 => {
      const id = item2['Id'];
      dict[id] = item2;
    });

    arr1.forEach(item1 => {
      const id = item1['Id'];

      if (dict.hasOwnProperty(id)) {
        const item2 = dict[id];

        if (typeof item1 === 'object' && typeof item2 === 'object') {
          this.compareJsonObjects(item1, item2, currentPath, changes, true);
        } else if (Array.isArray(item1) && Array.isArray(item2)) {
          this.compareJsonArrays(item1, item2, currentPath, changes);
        } else if (!this.deepEquals(item1, item2)) {
          if (item2 === null) {
            changes.push(new ChangeInfo(this.getLastSegment(currentPath), ChangeType.Delete, JSON.stringify(item1), "", id));
          } else {
            changes.push(new ChangeInfo(currentPath, ChangeType.Update, "", item2.toString(), id));
          }
        }

        delete dict[id];
      } else {
        changes.push(new ChangeInfo(this.getLastSegment(currentPath), ChangeType.Delete, JSON.stringify(item1), "", id));
      }
    });

    for (const item2 of Object.values(dict)) {
      changes.push(new ChangeInfo(this.getLastSegment(currentPath), ChangeType.Add, "", JSON.stringify(item2), item2['Id']));
    }
  }

  customDeserialize(obj, idMap = new Map()) {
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


  public stringifyWithCircularReferences(
    obj: any,
    isWell?: boolean,
    isAddWell: boolean = false
  ): string {
    const idMap = new WeakMap();
    let idCounter = 1;
  
    function escapeString(value: string): string {
      return value.replace(/'/g, "''");
    }
  
    function replacer(value: any, parentProp: string | null = null): any {
      if (typeof value === 'object' && value !== null) {
        if (value instanceof Date) {
          return formatUTC(value, "MM-dd-yyyy HH:mm:ss.SSS");
        }
  
        if (idMap.has(value)) {
          return { $ref: idMap.get(value) };
        }
  
        const currentId = idCounter++;
        idMap.set(value, currentId.toString());
  
        if (Array.isArray(value)) {
          return value.map((item: any) => replacer(item));
        } else {
          const result: any = { $id: currentId.toString() };
          for (const prop in value) {
            if (value.hasOwnProperty(prop) && prop !== '$id') {
              if (isWell && prop === 'Well') {
                result[prop] = { $ref: '1' };
              } else if (typeof value[prop] === 'string') {
                result[prop] = escapeString(value[prop]);
              } else {
                result[prop] = replacer(value[prop], prop);
              }
            }
          }
          return result;
        }
      }
      return value;
    }
  
    return JSON.stringify(replacer(obj));
  }
  
  private getSQLUpdateQueries(changeInfos: ChangeInfo[]): string[] {
    let queries: string[] = [];
    let tableBasedChangeInfos: { [key: string]: ChangeInfo[] } = {};

    changeInfos.forEach(changeInfo => {
      const pathSplit: string[] = changeInfo.path.split('.');
      let tableName: string = "Well";
  
      if (pathSplit.length > 1) {
        tableName = propertyNameHelper.propertyToTableName.get(pathSplit[pathSplit.length - 2]) || "Well";
      }
  
      const key: string = `${tableName}|${changeInfo.id.toString()}`;
  
      if (!tableBasedChangeInfos[key]) {
        tableBasedChangeInfos[key] = [];
      }
      tableBasedChangeInfos[key].push(changeInfo);
    });
  
    for (const key in tableBasedChangeInfos) {
      const [tableName, id] = key.split('|');
      let queryBuilder: string[] = [`UPDATE [${tableName}] SET`];
      let updateStatements: string[] = [];
  
      tableBasedChangeInfos[key].forEach(changeInfo => {
        let value: string | null = changeInfo.newValue;
  
        if (value === "") {
          value = "NULL";
        } else {
          value = `'${this.escapeSQLValue(value)}'`;
        }
  
        updateStatements.push(`[${changeInfo.path.split('.').pop()}] = ${value}`);
      });
  
      queryBuilder.push(updateStatements.join(", "));
      queryBuilder.push(`WHERE [Id] = '${id}';`);
  
      queries.push(queryBuilder.join(" "));
    }

    return queries;
  }
  
  private escapeSQLValue(value: string): string {
    // Normalize: collapse any run of 3+ consecutive quotes/braces back to a single character.
    // This prevents exponential growth from repeated SQL escaping across save cycles.
    // Runs of 3+ can only come from prior double-escaping (1→2→4→8…), never from legitimate input.
    value = value.replace(/'{3,}/g, "'").replace(/\{{3,}/g, "{").replace(/\}{3,}/g, "}");
    return value.replace(/'/g, "''").replace(/{/g, "{{").replace(/}/g, "}}");
  }
}
