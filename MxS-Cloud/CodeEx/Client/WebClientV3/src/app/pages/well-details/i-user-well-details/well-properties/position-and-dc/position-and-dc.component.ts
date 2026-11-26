import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

@Component({
  selector: 'app-position-and-dc',
  standalone: true,
  imports: [CommonModule,NzFormModule,FormsModule,NzCheckboxModule],
  templateUrl: './position-and-dc.component.html',
  styleUrls: ['./position-and-dc.component.less']
})

export class PositionAndDCComponent {

  constructor(public _internalUserCommonService : InternalUserCommonService) {}
  
}
