import { APP_INITIALIZER, ApplicationConfig, importProvidersFrom } from '@angular/core';
import { provideRouter } from '@angular/router';
import { NZ_I18N, en_US, provideNzI18n } from 'ng-zorro-antd/i18n';
import { routes } from './app.routes';
import {provideHttpClient, withInterceptors } from '@angular/common/http';
import { OktaAuthConfigService, OktaAuthModule } from '@okta/okta-angular';
import { OktaAuth } from '@okta/okta-auth-js';
import { authInterceptor } from './services/auth.interceptor';
import { mxsAuthInterceptor } from './services/mxs-auth.interceptor';
import { environment } from '../environments/environment';
import { icons } from './icons-provider';
import { provideNzIcons } from 'ng-zorro-antd/icon';
import { DatePipe, registerLocaleData } from '@angular/common';
import en from '@angular/common/locales/en';
import { FormsModule } from '@angular/forms';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { NzModalService } from 'ng-zorro-antd/modal';

registerLocaleData(en);

function configInitializer(configService: OktaAuthConfigService): () => void {
  return () => {
    configService.setConfig({
      oktaAuth: new OktaAuth({
        issuer: environment.ISSUER,
        clientId: environment.CLIENT_ID,
        redirectUri: environment.LOGIN_REDIRECT_URI,
        scopes: environment.scopes,
        maxClockSkew: 300,
      })
    });
  };
}

export const appConfig: ApplicationConfig = {
  providers: [
    importProvidersFrom(
      OktaAuthModule
    ),
    provideRouter(routes),
    provideHttpClient(withInterceptors([
      authInterceptor,
      mxsAuthInterceptor
    ])),
    { provide: APP_INITIALIZER, useFactory: configInitializer, deps: [OktaAuthConfigService], multi: true },
    { provide: NZ_I18N, useValue: en_US }, 
    provideNzIcons(icons), 
    provideNzI18n(en_US), 
    importProvidersFrom(FormsModule), 
    provideAnimationsAsync(), 
    NzModalService, // Add NzModalService provider for confirm guard
    DatePipe, // Add DatePipe provider for RunService
  ]
};
