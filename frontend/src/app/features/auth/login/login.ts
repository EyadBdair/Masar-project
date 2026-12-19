import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private auth = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  email = '';
  password = '';

  error = signal('');
  /** Shown after a successful registration (?registered=1). */
  registered = this.route.snapshot.queryParamMap.get('registered') === '1';

  saving = signal(false);

  async login() {
    if (this.saving()) return;
    if (!this.email.trim() || !this.password) {
      this.error.set('Please enter your email and password.');
      return;
    }

    this.error.set('');
    this.saving.set(true);
    const result = await this.auth.login(this.email, this.password);
    this.saving.set(false);
    if (!result.ok) {
      this.error.set(result.error);
      return;
    }

    // Redirect by role. A returnUrl is honoured only if it is a real in-app path
    // that matches the role (e.g. an admin is never sent to a student page).
    const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
    const isAdminUrl = !!returnUrl && returnUrl.startsWith('/admin');
    const safe =
      !!returnUrl &&
      returnUrl.startsWith('/') &&
      !returnUrl.startsWith('//') &&
      (result.role === 'Admin') === isAdminUrl;

    this.router.navigateByUrl(safe ? returnUrl! : this.auth.homeFor(result.role));
  }
}
