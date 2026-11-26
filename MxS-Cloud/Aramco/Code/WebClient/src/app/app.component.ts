import { Component, inject, OnInit } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterOutlet } from '@angular/router';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { CommonService } from './services/common.services';
import { CommonModule } from '@angular/common';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { FooterComponent } from './layout/footer/footer.component';
import { HeaderComponent } from './layout/header/header.component';
import { SidebarComponent } from './layout/sidebar/sidebar.component';

@Component({
  selector: 'app-root',
  imports: [CommonModule, RouterOutlet, NzIconModule, NzLayoutModule, NzMenuModule, NzResizableModule,HeaderComponent,SidebarComponent,FooterComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.less'
})
export class AppComponent implements OnInit{
  
  public isCollapsed:boolean = false;
  public siderWidth:number = 220;
  public id = -1;


  constructor(private router: Router,public _commonService:CommonService){
    
  }

  ngOnInit(): void {
    if (performance.navigation.type === 1) {
      this.router.navigate(['/']);
    }

    this.router.events.subscribe(event => {
      if (event instanceof NavigationEnd) {
        this._commonService.hideOtherInfo = event.url !== '/';
      }
    });
    
  }
  onSideResize({ width }: NzResizeEvent): void {
    cancelAnimationFrame(this.id);
    this.id = requestAnimationFrame(() => {
      this.siderWidth = width!;
    });
  }

  
  
  
}
