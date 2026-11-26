import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, throwError } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { catchError, map, tap, take, switchMap } from 'rxjs/operators';
import { of } from 'rxjs';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class MxsAuthorizationService {
  private isAuthorizedSubject = new BehaviorSubject<boolean>(false);
  private isCheckingSubject = new BehaviorSubject<boolean>(false);
  private hasCheckedOnce = false; // Track if we've done the initial check
  private userAuthRoleSubject = new BehaviorSubject<string | null>(null); // Store user's license level

  public isAuthorized$ = this.isAuthorizedSubject.asObservable();
  public isChecking$ = this.isCheckingSubject.asObservable();
  public userAuthRole$ = this.userAuthRoleSubject.asObservable();

  constructor(
    private http: HttpClient,
    private router: Router
  ) { }

  checkMxsAuthorization(): Observable<boolean> {
    this.isCheckingSubject.next(true);
    return this.http.get<any>(`${environment.baseUrl}/mxsauthuserusermanagement/ismxsauthuser`).pipe(
      map((response: any) => {
        const isAuthorized = response && response.Success === true && response.Data;
        this.isAuthorizedSubject.next(isAuthorized);
        // Extract and store user's authRole/license level if available
        const authRoleMap = ['Basic', 'Standard', 'Full', 'MWD'];
        const authRole = isAuthorized && response.Data.AuthRole !== undefined
          ? authRoleMap[response.Data.AuthRole]
          : null;
        this.userAuthRoleSubject.next(authRole);
        this.isCheckingSubject.next(false);
        this.hasCheckedOnce = true; // Mark that we've completed the initial check
        return isAuthorized;
      }),
      catchError(error => {
        console.error('Error checking MxS authorization:', error);
        this.isAuthorizedSubject.next(false);
        this.userAuthRoleSubject.next(null);
        this.isCheckingSubject.next(false);
        this.hasCheckedOnce = true; // Mark that we've completed the initial check
        return of(false);
      })
    );
  }
  /**
   * Returns the current user's license level (authRole)
   */
  getCurrentUserAuthRole(): string | null {
    return this.userAuthRoleSubject.value;
  }

  getCurrentAuthorizationStatus(): boolean {
    return this.isAuthorizedSubject.value;
  }

  hasCompletedInitialCheck(): boolean {
    return this.hasCheckedOnce;
  }

  resetAuthorizationStatus(): void {
    this.isAuthorizedSubject.next(false);
  }

  /**
   * Checks if user is authorized before allowing API calls
   * Returns observable that either proceeds or throws error
   */
  checkAuthorizationForApiCall(): Observable<boolean> {
    return this.isAuthorized$.pipe(
      take(1),
      map(isAuthorized => {
        if (!isAuthorized) {
          this.handleUnauthorizedApiAccess();
          throw new Error('User is not authorized to access MxS APIs');
        }
        return true;
      })
    );
  }

  /**
   * Handles unauthorized API access attempts
   */
  private handleUnauthorizedApiAccess(): void {
    console.warn('Unauthorized API access attempt blocked');
    this.router.navigate(['/unauthorized']);
  }

  /**
   * Wrapper method for services to ensure authorization before API calls
   */
  authorizedApiCall<T>(apiCall: () => Observable<T>): Observable<T> {
    return this.checkAuthorizationForApiCall().pipe(
      switchMap(() => apiCall()),
      catchError(error => {
        if (error.message === 'User is not authorized to access MxS APIs') {
          return throwError(() => new Error('Access denied: User not authorized for MxS operations'));
        }
        return throwError(() => error);
      })
    );
  }
}
