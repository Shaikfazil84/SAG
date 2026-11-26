import { Component, OnInit, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { OKTA_AUTH } from '@okta/okta-angular';
import { OktaAuth } from '@okta/okta-auth-js';
import { NzResultModule } from 'ng-zorro-antd/result';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { UserAccessService } from '../../services/user-access.service';

@Component({
  selector: 'app-login-callback',
  standalone: true,
  imports: [CommonModule, FormsModule, NzResultModule, NzButtonModule, NzInputModule, NzFormModule, NzSpinModule, NzAlertModule],
  templateUrl: './login-callback.component.html',
  styleUrls: ['./login-callback.component.less']
})
export class LoginCallbackComponent implements OnInit {
  isLoading = true;
  hasError = false;
  errorMessage = '';
  email = '';
  isSubmitting = false;
  requestSubmitted = false;
  emailError = '';

  constructor(
    @Inject(OKTA_AUTH) public oktaAuth: OktaAuth,
    private router: Router,
    private userAccessService: UserAccessService
  ) {}

  async ngOnInit(): Promise<void> {
    try {
      await this.oktaAuth.handleLoginRedirect();
      this.isLoading = false;
      // Okta restores the original URL automatically.
      // Only navigate to home if we're still on the callback page.
      if (this.router.url.includes('login/callback')) {
        this.router.navigate(['/']);
      }
    } catch (error: any) {
      this.isLoading = false;
      this.hasError = true;
      this.errorMessage = error?.message || 'An unexpected error occurred during login.';
    }
  }

  validateEmail(): boolean {
    this.emailError = '';
    if (!this.email || !this.email.trim()) {
      this.emailError = 'Please enter your email address.';
      return false;
    }
    const halPattern = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@halliburton\.com$/i;
    if (!halPattern.test(this.email.trim())) {
      this.emailError = 'Please enter a valid @halliburton.com email address.';
      return false;
    }
    return true;
  }

  submitAccessRequest(): void {
    if (!this.validateEmail()) {
      return;
    }
    this.isSubmitting = true;
    this.userAccessService.submitAccessRequest(this.email.trim()).subscribe({
      next: () => {
        this.isSubmitting = false;
        this.requestSubmitted = true;
      },
      error: (err) => {
        this.isSubmitting = false;
        this.emailError = err?.error?.message || 'Failed to submit request. Please try again or contact your administrator.';
      }
    });
  }
}
