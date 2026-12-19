import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const PHONE_PATTERN = /^\+?[0-9]{9,15}$/;

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  private auth = inject(AuthService);
  private router = inject(Router);

  fullName = '';
  email = '';
  phone = '';
  institution = '';
  major = '';
  password = '';
  confirmPassword = '';

  /** Field-level validation messages, keyed by field name. */
  errors = signal<Record<string, string>>({});
  message = signal('');

  private validate(): Record<string, string> {
    const e: Record<string, string> = {};
    if (!this.fullName.trim()) e['fullName'] = 'Full name is required.';
    if (!this.email.trim()) e['email'] = 'Email is required.';
    else if (!EMAIL_PATTERN.test(this.email.trim())) e['email'] = 'Please enter a valid email address.';
    if (!this.phone.trim()) e['phone'] = 'Phone number is required.';
    else if (!PHONE_PATTERN.test(this.phone.replace(/[\s-]/g, ''))) e['phone'] = 'Please enter a valid phone number (digits only).';
    if (!this.institution.trim()) e['institution'] = 'Educational institution is required.';
    if (!this.major.trim()) e['major'] = 'Major is required.';
    if (!this.password) e['password'] = 'Password is required.';
    else if (this.password.length < 6) e['password'] = 'Password must be at least 6 characters.';
    if (!this.confirmPassword) e['confirmPassword'] = 'Please confirm your password.';
    else if (this.password !== this.confirmPassword) e['confirmPassword'] = 'Passwords do not match.';
    return e;
  }

  saving = signal(false);

  async register() {
    if (this.saving()) return;
    this.message.set('');
    const errors = this.validate();
    this.errors.set(errors);
    if (Object.keys(errors).length) {
      return;
    }

    this.saving.set(true);
    const result = await this.auth.register({
      fullName: this.fullName.trim(),
      email: this.email.trim(),
      phone: this.phone.replace(/[\s-]/g, ''),
      institution: this.institution.trim(),
      major: this.major.trim(),
      password: this.password
    });
    this.saving.set(false);

    if (!result.ok) {
      if (result.error.includes('already registered')) this.errors.set({ email: result.error });
      else this.message.set(result.error);
      return;
    }

    this.router.navigate(['/login'], { queryParams: { registered: 1 } });
  }
}
