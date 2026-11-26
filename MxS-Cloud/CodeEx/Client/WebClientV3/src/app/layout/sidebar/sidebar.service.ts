import { Injectable } from '@angular/core';
import { CommonService } from '../../services/common.service';

@Injectable({
  providedIn: 'root'
})
export class SidebarService {

  public menuitems: any = [
    {
      name: "home",
      id: 101,
      index: 0,
      nzicon: "home",
      DisplayName: "Home",
      isVisible: true,
      expandStatus: false,
    },
    {
      name: "dashboard",
      id: 101,
      index: 1,
      nzicon: "dashboard",
      DisplayName: "Dashboard",
      isVisible: true,
      expandStatus: false,
    },
    {
      name: 'well-details',
      id: 102,
      index: 2,
      nzicon: "area-chart",
      DisplayName: "Well Details",
      isVisible: true,
      expandStatus: false,
    },
    {
      name: 'admin',
      id: 103,
      index: 3,
      nzicon: "user",
      DisplayName: "Admin",
      isVisible: true,
      expandStatus: false,
    },
    // {
    //   name: "workbench",
    //   id: 104,
    //   index: 1,
    //   DisplayName: "Workbench",
    //   isVisible: false,
    //   expandStatus: false,
    // },
    {
      name: "logs",
      id: 105,
      index: 1,
      nzicon: "exception",
      DisplayName: "Logs",
      isVisible: true,
      expandStatus: false,
    },
    {
      name: "power-bi",
      id: 106,
      index: 1,
      nzicon: "exception",
      DisplayName: "Power BI",
      isVisible: false,
      expandStatus: false,
    },
    {
      name: "customer-report",
      id: 107,
      index: 1,
      nzicon: "container",
      DisplayName: "Customer Report",
      isVisible: true,
      expandStatus: false,
    },
    {
      name: "clear-state",
      id: 108,
      index: 1,
      nzicon: "clear",
      DisplayName: "Clear User State",
      isVisible: true,
      expandStatus: false,
    },
    // {
    //   name: "observatory",
    //   id: 109,
    //   index: 1,
    //   nzicon: "eye",
    //   DisplayName: "Observatory",
    //   isVisible: true,
    //   expandStatus: false,
    // },

    // {
    //   name: "Billing-report",
    //   id: 109,
    //   index: 1,
    //   nzicon: "audit",
    //   DisplayName: "Billing Report",
    //   isVisible: true,
    //   expandStatus: false,
    // },

    // {
    //   name: "app-audio-settings",
    //   id: 110,
    //   index: 1,
    //   nzicon: "audio",
    //   DisplayName: "Audio Settings",
    //   isVisible: true,
    //   expandStatus: false,
    // },

    {
      name: "ifs",
      id: 111,
      index: 8,
      nzicon: "line-chart",
      DisplayName: "IFS",
      isVisible: true,
      expandStatus: false,
    },

  ]

  constructor(
    public _commonService: CommonService
  ){}

  public openHandler(index: number, openStatus: boolean = false): void {
    if(openStatus){
      this.menuitems[index].expandStatus = true;
    }

    this.menuitems.forEach(menu => {
      if (menu.index != index) {
        this.menuitems[menu.index].expandStatus = false;
      }
    });
  }
 
}
