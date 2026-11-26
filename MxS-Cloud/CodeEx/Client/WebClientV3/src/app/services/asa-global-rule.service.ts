import { Injectable, OnInit } from '@angular/core';
import { CommunicationService } from './communication.service';
import { GlobalRules } from '../models/Admin/GlobalRules';
import { Precondition } from '../models/Admin/Precondition';
import { catchError, of } from 'rxjs';
import { NzNotificationService } from 'ng-zorro-antd/notification';


declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Injectable({
  providedIn: 'root'
})
export class AsaGlobalRuleService implements OnInit {

  public preconditionRules: Precondition[] = [];
  public globalRulesData: GlobalRules[] = [];
  public precondarr: Array<any> = Array<any>();
  public selectedGlobalRules: any[] = [];

  public globalRuleHeaders: any = [
    {
      Order: 0,
      FriendlyName: "Select Rule",
      Visible: true,
      Variable: "SelectRule",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 100,
      columnKey: "SelectRule"
    },
    {
      Order: 1,
      FriendlyName: "Rule Name",
      Visible: true,
      Variable: "RuleName",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 100,
      columnKey: "RuleName"
    },
    {
      Order: 2,
      FriendlyName: "Precondition",
      Visible: true,
      SubName: "none",
      Variable: "PreConditionRuleId",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 150,
      columnKey: "PreConditionRuleId"
    },
    {
      Order: 2,
      FriendlyName: "Equation1",
      Visible: true,
      Variable: "LHS",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 200,
      columnKey: "LHS"
    },
    {
      Order: 3,
      FriendlyName: "Operator",
      Visible: true,
      Variable: "Operator",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 100,
      EnumName: "preConditionEnum",
      columnKey: "Operator"
    },
    {
      Order: 4,
      FriendlyName: "Equation2",
      Visible: true,
      Variable: "RHS",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 200,
      columnKey: "RHS"
    },
    {
      Order: 5,
      FriendlyName: "Unit",
      SubName: "unitless",
      Visible: true,
      Variable: "UnitSystem",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 80,
      columnKey: "UnitSystem"
    }
  ]
  public preConditionRuleHeaders: any = [
    {
      Order: 0,
      FriendlyName: "PreCondition Rule",
      Visible: true,
      Variable: "RuleName",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 150,
      columnKey: "RuleName"
    },
    {
      Order: 1,
      FriendlyName: "Equation1",
      Visible: true,
      Variable: "LHS",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 200,
      columnKey: "LHS"
    },
    {
      Order: 2,
      FriendlyName: "Operator",
      Visible: true,
      Variable: "Operator",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 100,
      EnumName: "operatorEnum",
      columnKey: "Operator"
    },
    {
      Order: 3,
      FriendlyName: "Equation2",
      Visible: true,
      Variable: "RHS",
      UnitName: "",
      FormatType: null,
      IsFrozen: false,
      ColumnWidth: 200,
      columnKey: "RHS"
    }
  ]

  constructor(
    public _communicationService: CommunicationService,
    private _notification: NzNotificationService,
  ) { }

  ngOnInit(): void {}

  public getGlobalRules() {
    this.fetchGlobalRuleData("/asa/globalrulesid", 'Fetching Global Rule', (data: GlobalRules[]) => {
      this.globalRulesData = data;
    });
  }

  public getPreconditionRules() {
    this.fetchGlobalRuleData("/asa/asapreconditonrules", ' ', (data: Precondition[]) => {
      this.precondarr = data;
      this.preconditionRules = data;
    });
  }

  private fetchGlobalRuleData(endpoint: string, msg, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, msg);
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

}
