import { Component, Inject, OnInit } from '@angular/core';
import { CommonService } from 'src/app/services/common.service';
import { OktaAuthService } from 'src/app/services/oktaAuth.service';

import { ThemeService } from 'src/app/services/theme.service';
import { environment } from 'src/environments/environment';


declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.less']
})



export class HeaderComponent implements OnInit {

  public isCollapsed = false;

  constructor(private _themeService: ThemeService,
    public oktaAuth: OktaAuthService,
  public _commonService:CommonService) {

    }

  async ngOnInit(): Promise<void> {

  }





  toggleTheme(): void {
    this._themeService.toggleTheme().then();
  }

  public updateSideBarCollapsedFunc(data: boolean) {
    this._commonService.updateSideBarCollapsedEvnt(data);
  }




}
