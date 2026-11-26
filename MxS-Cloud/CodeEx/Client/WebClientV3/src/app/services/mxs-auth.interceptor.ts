import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError, take } from 'rxjs';
import { MxsAuthorizationService } from './mxs-authorization.service';
import { OKTA_AUTH } from '@okta/okta-angular';

// Helper function to check if user is external
function isExternalUser(): boolean {
  try {
    const oktaAuth = inject(OKTA_AUTH);
    const idToken = oktaAuth.getIdToken();
    
    if (!idToken) {
      return false;
    }
    
    // Decode the ID token to get user email
    const tokenParts = idToken.split('.');
    if (tokenParts.length !== 3) {
      return false;
    }
    
    const decodedPayload = atob(tokenParts[1]);
    const tokenData = JSON.parse(decodedPayload);
    const email = tokenData.email || '';
    
    // External user if email doesn't contain @halliburton.com
    const isExternal = email && !email.toLowerCase().includes('@halliburton.com');
    
    if (isExternal) {
      console.log('[MXS Auth Interceptor] ✅ External user detected, allowing API call:', email);
    }
    
    return isExternal;
  } catch (error) {
    console.error('[MXS Auth Interceptor] Error checking user type:', error);
    return false;
  }
}

export const mxsAuthInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const mxsAuthService = inject(MxsAuthorizationService);
  
  // Allow the IsMxSAuthUser API call to proceed without authorization check
  const authCheckEndpoints = [
    '/ismxsauthuser',
    '/IsMxSAuthUser',
    'mxsauthuserusermanagement/ismxsauthuser'
  ];
  
  if (authCheckEndpoints.some(endpoint => req.url.includes(endpoint))) {
    return next(req);
  }
  
  // Allow authentication-related endpoints
  const allowedEndpoints = [
    '/auth',
    '/login',
    '/logout',
    '/token',
    '/oauth',
    '/connect',
    '/useraccess/request'
  ];
  
  if (allowedEndpoints.some(endpoint => req.url.includes(endpoint))) {
    return next(req);
  }
  
  // Skip authorization check for external users
  // Only internal users (@halliburton.com) need MxS authorization
  if (isExternalUser()) {
    return next(req);
  }
  
  // Check if user is authorized before allowing API calls
  // But only enforce this AFTER the initial authorization check is complete
  if (!mxsAuthService.hasCompletedInitialCheck()) {
    return next(req);
  }
  
  return mxsAuthService.isAuthorized$.pipe(
    take(1),
    switchMap(isAuthorized => {
      if (!isAuthorized) {
        // User is not authorized, redirect to unauthorized page
        router.navigate(['/unauthorized']);
        return throwError(() => new HttpErrorResponse({
          error: 'User is not authorized to access MxS APIs',
          status: 403,
          statusText: 'Forbidden'
        }));
      }
      
      // User is authorized, proceed with the request
      return next(req);
    }),
    catchError(error => {
      // Handle any errors that occur during the authorization check
      if (error.status === 403) {
        router.navigate(['/unauthorized']);
      }
      return throwError(() => error);
    })
  );
};
