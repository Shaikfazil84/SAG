import {Component, ElementRef} from '@angular/core';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';

declare function closeWindow()


@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.less'],
})


export class HomeComponent  {

  public authMessage : boolean = false
  
  constructor(
    private communicationService : CommunicationService,
    public commonService : CommonService,
    ){
      this.commonService.checkAuth()
    this.communicationService.saveToken().subscribe(data=>{
      this.authMessage = true
      setTimeout(() => {
        closeWindow()
      }, 3000);
    },(err)=>{
      this.authMessage = false
      closeWindow()

    })
  }
  

}

