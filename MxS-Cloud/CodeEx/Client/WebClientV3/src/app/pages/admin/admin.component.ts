import { Component } from '@angular/core';
import { HomeComponent } from './home/home.component';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { CommonModule } from '@angular/common';
import { MasterTemplateComponent } from './master-template/master-template.component';
import { HypercubeWebsiteComponent } from './hypercube-website/hypercube-website.component';
import { ToolCodesComponent } from './tool-codes/tool-codes.component';
import { WellManagementComponent } from './well-management/well-management.component';
import { BgsWebsiteComponent } from './bgs-website/bgs-website.component';
import { ObservatoryUpdaterComponent } from './observatory-updater/observatory-updater.component';
import { GlobalRulesComponent } from './global-rules/global-rules.component';
import { CacheManagerComponent } from './cache-manager/cache-manager.component';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { QueryComponent } from './query/query.component';
import { UsersComponent } from './users/users.component';
import { LogsComponent } from './logs/logs.component';
import { DynamicTitleService } from 'src/app/services/title.services';
import { UndoSaveComponent } from './undo-save/undo-save.component';
import { ArchiveComponent } from './archive/archive.component';
import { UserAccessComponent } from './user-access/user-access.component';
import { WebhookIntegrationsComponent } from './webhook-integrations/webhook-integrations.component';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule,NzButtonModule,HomeComponent,MasterTemplateComponent,HypercubeWebsiteComponent,
            ToolCodesComponent,WellManagementComponent,BgsWebsiteComponent,ObservatoryUpdaterComponent,
            GlobalRulesComponent,CacheManagerComponent,NzSpinModule,QueryComponent,UsersComponent,LogsComponent,UndoSaveComponent,ArchiveComponent,UserAccessComponent,WebhookIntegrationsComponent],
            providers:[DynamicTitleService],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.less'
})

export class AdminComponent {

  isWebpageLoader:boolean = false;
  constructor(public _internalUserCommonService : InternalUserCommonService,
    private dynamicTitleService:DynamicTitleService
  ){
    this.dynamicTitleService.init('Admin');
  }

  public selectedTabIndex = 0;
  public tabs = [
    { title: 'Home' },
    { title: 'Master Template' },
    { title: 'HyperCube WebSite' },
    { title: 'Tool Code' },
    { title: 'Well Management' },
    { title: 'BGS WebSite' },
    { title: 'Observatory Updater' },
    { title: 'Global Rule' },
    { title: 'Cache Manager' },
    {title:'Undo Save'},
    {title:'Archive'},
    {title:'User Access'},
    {title:'Erdos/ToolHub Integrations'}
  ];

  public selectTab(index: number): void {
    this.selectedTabIndex = index;
  }

}
