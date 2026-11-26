import { Injectable, Inject, OnInit } from '@angular/core';
import { Subject, interval, of } from 'rxjs';
import { OKTA_AUTH, OktaAuthStateService } from '@okta/okta-angular';
import OktaAuth, { Tokens, TokenResponse, IDToken } from '@okta/okta-auth-js';
import { switchMap, catchError } from 'rxjs/operators';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root',
})
export class authService implements OnInit {
  userInfo: any;
  public authStateSubject = new Subject<boolean>();
  public isAuthenticated: boolean = false;
  private loginInProgress = false;
  private codeVerifierKey = 'pkce_code_verifier';

  constructor(
    private oktaAuthState: OktaAuthStateService,
    @Inject(OKTA_AUTH) public oktaAuth: OktaAuth
  ) {
      if (!environment.userauthentication) {
      let user :any = {
        email: 'RigSiteUser@Halliburton.com'
      }
      this.userInfo = user;
    }
    this.oktaAuthState.authState$.subscribe(async (authState) => {
      this.isAuthenticated = authState.isAuthenticated ?? false;
      this.authStateSubject.next(this.isAuthenticated);
      if (this.isAuthenticated) {
        await this.getUserInfo();
      }
    });

    // this.startSilentTokenRefresh();
  }

  ngOnInit() {

  }

  async getUserInfo() {
    try {
      const tokens: Tokens = await this.oktaAuth.tokenManager.getTokens();
      const idToken = tokens.idToken as IDToken;
      if (idToken) {
        this.userInfo = this.decodeIdToken(idToken.idToken);
        console.log('User info updated.');
      }
    } catch (error) {
      console.error('Error fetching user info:', error);
    }
  }

  decodeIdToken(token: string): any {
    const tokenParts = token.split('.');
    if (tokenParts.length !== 3) {
      throw new Error('Invalid ID Token format');
    }
    const decodedPayload = atob(tokenParts[1]);
    return JSON.parse(decodedPayload);
  }

  logout() {
    this.oktaAuth.signOut();
  }

  startSilentTokenRefresh() {
    interval(15 * 60 * 1000)
      .pipe(
        switchMap(() => this.renewTokens()),
        catchError((error) => {
          console.error('Error in silent token refresh:', error);
          return of(null);
        })
      )
      .subscribe();
  }

  async renewTokens() {
    try {
      console.log('Attempting silent token renewal...');
      const tokenResponse = await this.oktaAuth.token.getWithoutPrompt({
        responseType: ['token', 'id_token'],
        scopes: ['openid', 'email', 'profile'],
        prompt: 'none',
        timeout: 5000, // Ensure timeout is reasonable
      });
  
      const { accessToken, idToken } = tokenResponse.tokens;
  
      if (accessToken && idToken) {
        await this.oktaAuth.tokenManager.setTokens({ accessToken, idToken });
        console.log('Session extended silently.');
        return { accessToken, idToken };
      } else {
        console.warn('Tokens not returned correctly.');
        return null;
      }
    } catch (error) {
      if (error.name === 'AuthSdkError' && error.message.includes('OAuth flow timed out')) {
        console.error('Silent token renewal timed out. Checking session...');
        return await this.checkSessionAndHandlePopupLogin();
      } else {
        console.error('Error renewing tokens:', error);
        return null;
      }
    }
  }
  
  async checkSessionAndHandlePopupLogin() {
    try {
      const sessionExists = await this.oktaAuth.session.exists();
      if (sessionExists) {
        console.log('Session exists. Attempting popup login...');
        return await this.handleLoginPopup();
      } else {
        console.warn('No active session found. Redirecting to login...');
        await this.oktaAuth.signInWithRedirect();
        return null;
      }
    } catch (error) {
      console.error('Error checking session or handling popup login:', error);
      return null;
    }
  }
  
  async handleLoginPopup() {
    try {
      const tokenResponse = await this.oktaAuth.token.getWithPopup({
        responseType: ['token', 'id_token'],
        scopes: ['openid', 'email', 'profile'],
        redirectUri: window.location.origin + '/callback', // Ensure this matches Okta settings
      });
  
      const { accessToken, idToken } = tokenResponse.tokens;
  
      if (accessToken && idToken) {
        await this.oktaAuth.tokenManager.setTokens({ accessToken, idToken });
        return { accessToken, idToken };
      } else {
        console.warn('No tokens returned from popup.');
        return null;
      }
    } catch (error) {
      console.error('Error refreshing tokens via popup:', error);
      return null;
    }
  }
  
  
  
  
  
  
  
  

}
