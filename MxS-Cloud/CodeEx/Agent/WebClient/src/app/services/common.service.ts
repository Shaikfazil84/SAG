import { AfterViewInit, EventEmitter, Injectable, OnInit,Inject } from '@angular/core';
import { OktaAuthService } from 'src/app/services/oktaAuth.service';
import { OktaAuthStateService, OKTA_AUTH } from '@okta/okta-angular';
import { OktaAuth } from '@okta/okta-auth-js';
import { environment } from 'src/environments/environment';
import { ActivatedRoute, Router } from '@angular/router';

interface Claim {
  claim: string;
  value: string;
}

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Injectable({
  providedIn: 'root'
})
export class CommonService implements OnInit, AfterViewInit {

  public sideBarCollapsedEvnt: EventEmitter<any> = new EventEmitter();

  public insiteServerStatus : boolean = true;

  //Auth //
  public env = environment;
  public userInfo: any = null;
  userName: string;
  userEmail: string = "";
  isAuthenticated: boolean;
  userClaims: any;
  idToken;
  claims: Array<Claim>;
  public logListArr: Array<any> = new Array<any>();


  // Max Survey Client //

  constructor( public oktaAuthService: OktaAuthService,
    public authService: OktaAuthStateService,
    private _router : Router,
    @Inject(OKTA_AUTH) public oktaAuth: OktaAuth) {
  }

 
  ngOnInit() {
    
  }

  

  // async checkAuth(){
  //   if (environment.userauthentication) {
  //     if (localStorage.getItem("UserInfo") !== undefined && localStorage.getItem("UserInfo") !== null) {
  //       this.userInfo = JSON.parse(localStorage.getItem("UserInfo"))
  //     }
  //     else {
  //       await this.authService.authState$.subscribe(
  //         {
  //           next:
  //             authenticated => {
  //               if (authenticated) {
  //                 this.isAuthenticated = true;
  //                 loadingServiceShow(1, 'addwellbtn', true, 'Initializing ');
  //                 this.oktaAuth.getUser().then((data) => {
  //                   loadingServiceHide('addwellbtn');
  //                   this.userInfo = data;
  //                   console.log(' this.userInfo',  this.userInfo)
  //                   localStorage.setItem("UserInfo", JSON.stringify(this.userInfo))
  //                 },(err)=>{
  //                   loadingServiceHide('addwellbtn');
  //                 });
  //               }
  //             }
  //         }
  //       )
  //     }

  //   }
  // }
  
  // async logout() {
  //   await this.oktaAuth.signOut();
  // }

  ngAfterViewInit(): void { }

  public updateSideBarCollapsedEvnt(isCollapsed: boolean) {
    this.sideBarCollapsedEvnt.emit(isCollapsed);
  }

      
 


}

