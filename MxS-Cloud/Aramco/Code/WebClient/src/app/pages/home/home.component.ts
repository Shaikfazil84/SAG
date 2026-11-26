import { CommonModule } from '@angular/common';
import {Component} from '@angular/core';
import { CommonService } from '../../services/common.services';
import { CardComponent } from './card/card.component';
import { GridComponent } from './grid/grid.component';
import { MapComponent } from './map/map.component';


@Component({
  selector: 'app-home',
  imports: [CommonModule,CardComponent,GridComponent,MapComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.less'
})
export class HomeComponent {

  constructor(public _commonService: CommonService) {}




}




