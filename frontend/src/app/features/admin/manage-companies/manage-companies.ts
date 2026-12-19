import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { apiError } from '../../../core/api-error';
import { StoreService } from '../../../core/store.service';

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const PHONE_PATTERN = /^\+?[0-9]{8,15}$/;

@Component({
  selector: 'app-manage-companies',
  imports: [FormsModule],
  templateUrl: './manage-companies.html'
})
export class ManageCompanies {
  store = inject(StoreService);

  search = signal('');
  showForm = signal(false);
  error = signal('');
  notice = signal('');
  pageError = signal('');
  saving = signal(false);
  form = this.blank();

  rows = computed(() => {
    const q = this.search().trim().toLowerCase();
    return this.store.companies().filter(c => !q || c.name.toLowerCase().includes(q) || c.location.toLowerCase().includes(q));
  });

  private blank() {
    return { id: undefined as number | undefined, name: '', location: '', email: '', phone: '', website: '', description: '' };
  }

  openAdd() {
    this.form = this.blank();
    this.error.set('');
    this.showForm.set(true);
  }

  openEdit(id: number) {
    const c = this.store.companies().find(x => x.id === id);
    if (!c) return;
    this.form = { ...c };
    this.error.set('');
    this.showForm.set(true);
  }

  async save() {
    const f = this.form;
    if (!f.name.trim() || !f.location.trim()) {
      this.error.set('Company name and location are required.');
      return;
    }
    if (f.email.trim() && !EMAIL_PATTERN.test(f.email.trim())) {
      this.error.set('Please enter a valid email address.');
      return;
    }
    if (f.phone.trim() && !PHONE_PATTERN.test(f.phone.replace(/[\s-]/g, ''))) {
      this.error.set('Please enter a valid phone number (digits only).');
      return;
    }
    const duplicate = this.store.companies().some(c => c.id !== f.id && c.name.trim().toLowerCase() === f.name.trim().toLowerCase());
    if (duplicate) {
      this.error.set('A company with this name already exists.');
      return;
    }
    this.saving.set(true);
    try {
      await this.store.saveCompany({ ...f, name: f.name.trim(), location: f.location.trim() });
      this.showForm.set(false);
      this.pageError.set('');
      this.notice.set(f.id ? 'Company updated.' : 'Company added.');
    } catch (e) {
      this.error.set(apiError(e));
    } finally {
      this.saving.set(false);
    }
  }

  /** Runs an action started from the table and reports the result above it. */
  private async run(action: Promise<void>, done: string) {
    this.notice.set('');
    this.pageError.set('');
    try {
      await action;
      this.notice.set(done);
    } catch (e) {
      this.pageError.set(apiError(e));
    }
  }

  remove(id: number, name: string) {
    if (this.store.companyInUse(id)) {
      this.notice.set('');
      alert(`"${name}" cannot be deleted because it has opportunities. Delete or reassign those opportunities first.`);
      return;
    }
    if (confirm(`Delete company "${name}"?`)) {
      this.run(this.store.deleteCompany(id), 'Company deleted.');
    }
  }
}
