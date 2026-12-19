import { NgIf } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { Experience } from '../../../core/models';
import { apiError } from '../../../core/api-error';
import { StoreService } from '../../../core/store.service';

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const PHONE_PATTERN = /^\+?[0-9]{9,15}$/;
const MAX_CV_BYTES = 5 * 1024 * 1024;

@Component({
  selector: 'app-profile',
  imports: [FormsModule, RouterLink, NgIf],
  templateUrl: './profile.html',
  styleUrl: './profile.css'
})
export class Profile {
  private auth = inject(AuthService);
  private store = inject(StoreService);

  isEditing = signal(false);
  message = signal('');
  error = signal('');

  user = this.auth.user;
  applicationsCount = computed(
    () => this.store.applications().filter(a => a.studentId === this.user()?.id).length
  );

  /** Editable copy: the real profile only changes when "Save" succeeds. */
  form = { fullName: '', email: '', phone: '', institution: '', major: '', skills: '', experiences: [] as Experience[], cvFileName: '' };
  saving = signal(false);
  private cvFile: File | null = null;

  constructor() {
    this.loadForm();
  }

  private loadForm() {
    const u = this.user();
    if (!u) return;
    this.cvFile = null;
    this.form = {
      fullName: u.fullName, email: u.email, phone: u.phone, institution: u.institution,
      major: u.major, skills: u.skills, experiences: u.experiences.map(e => ({ ...e })), cvFileName: u.cvFileName
    };
  }

  editProfile() {
    this.loadForm();
    this.error.set('');
    this.message.set('');
    this.isEditing.set(true);
  }

  cancel() {
    this.loadForm();
    this.isEditing.set(false);
    this.error.set('');
  }

  onCvSelected(event: Event) {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    const okType = /\.(pdf|doc|docx)$/i.test(file.name);
    if (!okType) {
      this.error.set('CV must be a PDF or Word file (.pdf, .doc, .docx).');
      return;
    }
    if (file.size > MAX_CV_BYTES) {
      this.error.set('CV file must be smaller than 5 MB.');
      return;
    }
    // Uploaded when the profile is saved.
    this.error.set('');
    this.cvFile = file;
    this.form.cvFileName = file.name;
  }

  addExperience() {
    this.form.experiences.push({ title: '', organization: '', startDate: '', endDate: '' });
  }

  removeExperience(index: number) {
    this.form.experiences.splice(index, 1);
  }

  async downloadCv() {
    const u = this.user();
    if (!u) return;
    this.error.set('');
    try {
      await this.store.downloadCv(u.id, u.cvFileName);
    } catch {
      this.error.set('Your CV file is not available on the server. Please upload it again.');
    }
  }

  async saveProfile() {
    if (this.saving()) return;
    const u = this.user();
    if (!u) return;
    const f = this.form;

    if (!f.fullName.trim() || !f.email.trim() || !f.phone.trim() || !f.institution.trim() || !f.major.trim()) {
      this.error.set('Please fill in all required fields.');
      return;
    }
    if (!EMAIL_PATTERN.test(f.email.trim())) {
      this.error.set('Please enter a valid email address.');
      return;
    }
    const phone = f.phone.replace(/[\s-]/g, '');
    if (!PHONE_PATTERN.test(phone)) {
      this.error.set('Please enter a valid phone number (digits only).');
      return;
    }
    if (f.experiences.some(e => !e.title.trim())) {
      this.error.set('Please enter a title for every experience, or remove the empty ones.');
      return;
    }
    if (f.experiences.some(e => e.startDate && e.endDate && e.endDate < e.startDate)) {
      this.error.set('The end date of an experience cannot be before its start date.');
      return;
    }

    this.error.set('');
    this.saving.set(true);
    try {
      await this.auth.updateProfile({
        fullName: f.fullName.trim(), email: f.email.trim(), phone,
        institution: f.institution.trim(), major: f.major.trim(),
        skills: f.skills.split(',').map(s => s.trim()).filter(Boolean),
        experiences: f.experiences.map(e => ({ ...e, title: e.title.trim(), organization: e.organization.trim() }))
      });
      if (this.cvFile) {
        await this.auth.uploadCv(this.cvFile);
      }
      this.loadForm();
      this.isEditing.set(false);
      this.message.set('Profile updated successfully!');
    } catch (e) {
      this.error.set(apiError(e));
    } finally {
      this.saving.set(false);
    }
  }
}
