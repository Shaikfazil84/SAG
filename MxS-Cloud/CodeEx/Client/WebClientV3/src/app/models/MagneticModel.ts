import { v4 as guid } from 'uuid';

export class MagneticModel {
    Id: any = guid();
    Name: string = '';
    Description: string = '';
    DeletedBy: string = '';
    CreatedBy: string = '';
  
    constructor(model?: Partial<MagneticModel>) {
      if (model) {
        Object.assign(this, model);
      }
    }
  }
  

