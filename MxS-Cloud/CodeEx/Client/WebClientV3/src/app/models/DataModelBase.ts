import { v4 as uuidv4 } from 'uuid';

export class DataModelBase {
	Id: any;
	CreatedBy: string;
	CreatedTime: Date;
	LastEditedBy: string;
	LastEditedTime: Date;

	constructor() {
		this.Id = uuidv4();
	}
}

