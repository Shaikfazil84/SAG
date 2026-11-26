import {Injectable } from '@angular/core';
import { HttpClient,  HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { throwError } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CommunicationService {

  constructor(private _http: HttpClient) {}



  public error(err: any) {
    console.warn(`ERROR(${err.code}): ${err.message}`);
  }

  public handleError(error: HttpErrorResponse) {
    let errorMessage = 'Unknown error!';
    if (error.error instanceof ErrorEvent) {
      // Client-side errors
      errorMessage = `Error: ${error.error.message}`;
    } else {
      // Server-side errors
      errorMessage = `Error Code: ${error.status}\nMessage: ${error.message}\nResponseError: ${error.error}`;
    }
    console.log(errorMessage);
    return throwError(errorMessage);
  }

  public saveToken(){
    let accessToken = localStorage.getItem('okta-token-storage')
    return this._http.post(`${environment.baseUrl}/SaveToken`, JSON.parse(accessToken).accessToken)
  }


}
