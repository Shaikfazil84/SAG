import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface AccessRequest {
  Id?: number;
  Email: string;
  RequestedAt?: string;
  Status?: string;
}

export interface OktaUserInfo {
  userId: string;
  email: string;
  displayName: string;
}

@Injectable({
  providedIn: 'root'
})
export class UserAccessService {

  private readonly baseEndpoint = '/useraccess';

  constructor(private http: HttpClient) {}

  /** Submit an access request (unauthenticated — called from error page) */
  submitAccessRequest(email: string): Observable<any> {
    return this.http.post(`${environment.baseUrl}${this.baseEndpoint}/request`, { email });
  }

  /** Get all pending access requests (admin only) */
  getPendingRequests(): Observable<any> {
    return this.http.get(`${environment.baseUrl}${this.baseEndpoint}/pending`);
  }

  /** Approve an access request — backend calls Okta APIs (admin only) */
  approveRequest(requestId: number): Observable<any> {
    return this.http.post(`${environment.baseUrl}${this.baseEndpoint}/approve`, { requestId });
  }

  /** Reject/dismiss an access request (admin only) */
  rejectRequest(requestId: number): Observable<any> {
    return this.http.post(`${environment.baseUrl}${this.baseEndpoint}/reject`, { requestId });
  }

  /** Manually add an internal user to the Okta group — backend calls Okta APIs (admin only) */
  addInternalUser(email: string): Observable<any> {
    return this.http.post(`${environment.baseUrl}${this.baseEndpoint}/add-internal-user`, { email });
  }
}
