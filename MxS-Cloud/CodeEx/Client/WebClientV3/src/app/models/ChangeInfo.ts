export enum ChangeType {
    Add = 'Add',
    Delete = 'Delete',
    Update = 'Update',
  }

  export class ChangeInfo {
    path: string = '';
    changeType: ChangeType = ChangeType.Add;
    oldValue: string = '';
    newValue: string = '';
    id: string;
  
    constructor(path: string, changeType: ChangeType, oldValue: string, newValue: string, id: string) {
      this.path = path;
      this.changeType = changeType;
      this.oldValue = oldValue;
      this.newValue = newValue;
      this.id = id;
    }
  }