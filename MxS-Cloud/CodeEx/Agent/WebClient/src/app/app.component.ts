import { Component, Inject, OnInit } from '@angular/core';
import { ThemeService } from './services/theme.service';
import { OKTA_AUTH } from '@okta/okta-angular';
import { OktaAuth } from '@okta/okta-auth-js';
import { Router } from '@angular/router';
import { CommonService } from './services/common.service';
import { OktaAuthService } from './services/oktaAuth.service';


@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.less']
})
export class AppComponent implements OnInit{
  title = 'BaseTemplateWithAuth';

  isCollapsed = false;

  constructor(private themeService: ThemeService,
    private _commonService : CommonService,
    private oauthService: OktaAuthService,
    private router: Router,
    @Inject(OKTA_AUTH) public oktaAuth: OktaAuth,) {}

    async ngOnInit() {
      // if(!window.location.href.endsWith('/home') && !window.location.href.includes('/login') && !window.location.href.includes('/open-well')){
      //   this.router.navigate(['/home']);
      // }
    }

  toggleTheme(): void {
    this.themeService.toggleTheme().then();

    
  }

  

}
