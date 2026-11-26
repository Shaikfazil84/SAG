import { Component, Inject, OnInit } from '@angular/core';
import { OKTA_AUTH } from '@okta/okta-angular';
import { OktaAuth } from '@okta/okta-auth-js';


@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.less']
})
export class AppComponent implements OnInit{
  title = 'BaseTemplateWithAuth';

  isCollapsed = false;

  constructor(@Inject(OKTA_AUTH) public oktaAuth: OktaAuth,) {}

    async ngOnInit() {
   
    }


}
