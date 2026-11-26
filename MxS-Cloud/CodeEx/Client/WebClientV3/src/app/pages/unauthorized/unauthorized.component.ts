import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzResultModule } from 'ng-zorro-antd/result';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { Router } from '@angular/router';
import { authService } from '../../services/auth.service';
import { CommonService } from '../../services/common.service';

@Component({
  selector: 'app-unauthorized',
  standalone: true,
  imports: [CommonModule, NzResultModule, NzButtonModule],
  templateUrl: './unauthorized.component.html',
  styleUrls: ['./unauthorized.component.less']
})
export class UnauthorizedComponent {
  constructor(
    private router: Router,
    private authService: authService,
    public commonService: CommonService
  ) {}

  logout() {
    this.authService.logout();
  }
}
