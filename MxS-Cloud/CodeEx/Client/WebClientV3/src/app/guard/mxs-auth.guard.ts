import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { MxsAuthorizationService } from '../services/mxs-authorization.service';
import { OKTA_AUTH } from '@okta/okta-angular';
import { tap, map } from 'rxjs/operators';
import { of } from 'rxjs';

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
    } else {
    }
    
    return isExternal;
  } catch (error) {
    console.error('[MXS Auth Guard] Error checking user type:', error);
    return false;
  }
}

export const mxsAuthGuard: CanActivateFn = (route, state) => {
  const mxsAuthService = inject(MxsAuthorizationService);
  const router = inject(Router);

  // Only check authorization for internal users (@halliburton.com emails)
  // External users should bypass this check
  if (isExternalUser()) {
    return of(true);
  }

  // Check MxS authorization and license level for internal users only
  return mxsAuthService.checkMxsAuthorization().pipe(
    map(isAuthorized => {
      const isAdminRoute = state.url.startsWith('/admin');
      const authRole = mxsAuthService.getCurrentUserAuthRole();
      
      if(authRole == null){
        return
      }
      if (!isAuthorized || (isAdminRoute && authRole === 'Basic')) {
        router.navigate(['/unauthorized']);
        return false;
      }
      return true;
    })
  );
};
