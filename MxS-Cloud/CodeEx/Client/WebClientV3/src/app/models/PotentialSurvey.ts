import { RawSurvey } from './RawSurvey ';

export class PotentialSurvey {
  RawSurvey: RawSurvey;
  IsNew: boolean;

  constructor() {
    this.RawSurvey = new RawSurvey();
    this.IsNew = false;
  }
}
