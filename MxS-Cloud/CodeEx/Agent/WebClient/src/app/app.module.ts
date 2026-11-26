import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { NZ_I18N } from 'ng-zorro-antd/i18n';
import { en_US } from 'ng-zorro-antd/i18n';
import { CommonModule, registerLocaleData } from '@angular/common';
import en from '@angular/common/locales/en';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { AppInitializerProvider } from './services/app-initializer.service';
import { SharedModule } from './module/shared.module';
import { FooterComponent } from './layout/footer/footer.component';
import { HeaderComponent } from './layout/header/header.component';
import { SidebarComponent } from './layout/sidebar/sidebar.component';
import { environment } from 'src/environments/environment';
import { OktaAuth } from '@okta/okta-auth-js';
import { TokenInterceptorService } from './services/TokenInterceptor.service';
import {OKTA_CONFIG,OktaAuthModule} from '@okta/okta-angular';


registerLocaleData(en);
// Check if this is a fresh launch (new browser session) or same-session reload
if (!sessionStorage.getItem('appInitialized')) {
  // Fresh launch: default to AzureProduction
  localStorage.setItem('serverName', 'AzureStage');
  sessionStorage.setItem('appInitialized', 'true');
}
// If sessionStorage exists, it means we're in the same session (user might have switched servers)
// so we keep whatever is in localStorage

let scopes = ['openid', 'profile', 'email', 'address', 'phone', 'offline_access'];

let config;
 if (localStorage.getItem('serverName') === 'AzureStage') {
  config = {
    issuer: environment.stageISSUER,
    clientId: environment.stageCLIENT_ID,
    redirectUri: environment.LOGIN_REDIRECT_URI,
    scopes: scopes,
    pkce: true
  };
}
else if (localStorage.getItem('serverName') === 'AzureProduction') {
  config = {
    issuer: environment.prodISSUER,
    clientId: environment.prodCLIENT_ID,
    redirectUri: environment.LOGIN_REDIRECT_URI,
    scopes: environment.prodScopes,
    pkce: true
  };
}
else if (localStorage.getItem('serverName') === 'MxSLocal') {
  config = {
    issuer: environment.localISSUER,
    clientId: environment.localCLIENT_ID,
    redirectUri: environment.LOGIN_REDIRECT_URI,
    scopes: scopes,
    pkce: true,
    tokenManager: {
      autoRenew: true,
      secure: true,
    },
  };
}


const oktaAuth = new OktaAuth(config);
  
@NgModule({
  declarations: [
    AppComponent,
    HeaderComponent,
    FooterComponent,
    SidebarComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    CommonModule,
    SharedModule,
    FormsModule,
    ReactiveFormsModule ,
    HttpClientModule,
    BrowserAnimationsModule,
    OktaAuthModule,
  ],
  providers: [
    AppInitializerProvider, 
    { provide: OKTA_CONFIG, useValue: { oktaAuth } },
    {
      provide: HTTP_INTERCEPTORS,
      useClass: TokenInterceptorService,
      multi: true
    },
    { provide: NZ_I18N, useValue: en_US }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
