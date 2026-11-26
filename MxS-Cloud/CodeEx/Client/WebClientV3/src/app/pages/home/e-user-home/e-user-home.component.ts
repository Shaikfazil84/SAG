import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableModule } from 'ng-zorro-antd/table';
import { ExternalUserCommonService } from 'src/app/services/external-user-common.service';

@Component({
  selector: 'app-e-user-home',
  standalone: true,
  imports: [CommonModule, NzTableModule, NzResizableModule, NzButtonModule, NzIconModule],
  templateUrl: './e-user-home.component.html',
  styleUrl: './e-user-home.component.less'
})

export class ExternalUserHomeComponent implements OnInit {

  public selectedExternalUserData: any[] = [];
  public lastSelectedRow: number | null = null;
  public externalUserHeadersWellList = [
    {
      title: 'Well Name',
      width: '220px'
    },
    {
      title: 'Well Status',
      width: '100px'
    },
    {
      title: 'Customer',
      width: '100px'
    },
    {
      title: 'Directional Company',
      width: '120px'
    },
    {
      title: 'Rig',
      width: '100px'
    },
    // {
    //   title: 'Elevation (ft)',
    //   width: '100px'
    // },
    // {
    //   title: 'Northings/Y (ft)',
    //   width: '100px'
    // },
    // {
    //   title: 'Eastings/X (ft)',
    //   width: '100px'
    // },
    {
      title: 'Latitude',
      width: '100px'
    },
    {
      title: 'Longitude',
      width: '100px'
    },
    // {
    //   title: 'Total Correction (°)',
    //   width: '100px'
    // },
    // {
    //   title: 'North Reference',
    //   width: '80px'
    // },
    {
      title: 'Actions',
      width: '60px'
    }
  ];

  constructor(public _externalUserCommonService: ExternalUserCommonService) { }

  ngOnInit(): void { }

  onResize({ width }: NzResizeEvent, col: string): void {
    this.externalUserHeadersWellList = this.externalUserHeadersWellList.map(e => (e.title === col ? { ...e, width: `${width}px` } : e));
  }

  public isSelected(rowData: any): boolean {
    return this.selectedExternalUserData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedExternalUserData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedExternalUserData = [];
    this.lastSelectedRow = null;
  }

}