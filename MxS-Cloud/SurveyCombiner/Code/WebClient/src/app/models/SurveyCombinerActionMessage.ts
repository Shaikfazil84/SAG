import { MessageTypeEnum } from "../enums/MessageTypeEnum";

export class SurveyCombinerActionMessage{
    dateTimeInUTC: Date;
    messageType: MessageTypeEnum;
    message: string;
}