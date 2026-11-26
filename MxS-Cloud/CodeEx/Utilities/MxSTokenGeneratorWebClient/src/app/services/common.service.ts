import { AfterViewInit,  Injectable, OnInit,Inject } from '@angular/core';
import { OktaAuthService } from 'src/app/services/oktaAuth.service';
import { OktaAuthStateService, OKTA_AUTH } from '@okta/okta-angular';
import { OktaAuth } from '@okta/okta-auth-js';
import { environment } from 'src/environments/environment';

interface Claim {
  claim: string;
  value: string;
}


@Injectable({
  providedIn: 'root'
})
export class CommonService implements OnInit, AfterViewInit {


  //Auth //
  public env = environment;
  public userInfo: any = null;
  userName: string;
  userEmail: string = "";
  isAuthenticated: boolean;
  userClaims: any;
  idToken;
  claims: Array<Claim>;


  


  // Max Survey Client //

  constructor( public oktaAuthService: OktaAuthService,
    public authService: OktaAuthStateService,
    @Inject(OKTA_AUTH) public oktaAuth: OktaAuth) {
  }

 
  ngOnInit() {
  }

  async checkAuth(){
    if (environment.userauthentication) {
      if (localStorage.getItem("UserInfo") !== undefined && localStorage.getItem("UserInfo") !== null) {
        this.userInfo = JSON.parse(localStorage.getItem("UserInfo"))
      }
      else {
        await this.authService.authState$.subscribe(
          {
            next:
              authenticated => {
                if (authenticated) {
                  this.isAuthenticated = true;
                  this.oktaAuth.getUser().then((data) => {
                    this.userInfo = data;
                    console.log(' this.userInfo',  this.userInfo)
                    localStorage.setItem("UserInfo", JSON.stringify(this.userInfo))
                  },(err)=>{
                  });
                }
              }
          }
        )
      }
      }

    
  }
  
 logout() {
    this.oktaAuthService.logout();
  }

  ngAfterViewInit(): void { }

      
 


}

