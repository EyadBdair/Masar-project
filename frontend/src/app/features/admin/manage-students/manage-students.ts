import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { User } from '../../../core/models';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-manage-students',
  imports: [FormsModule],
  templateUrl: './manage-students.html'
})
export class ManageStudents {
  private store = inject(StoreService);

  search = signal('');
  selected = signal<User | null>(null);
  error = signal('');

  rows = computed(() => {
    const q = this.search().trim().toLowerCase();
    return this.store
      .users()
      .filter(u => u.role === 'Student')
      .filter(
        u =>
          !q ||
          u.fullName.toLowerCase().includes(q) ||
          u.email.toLowerCase().includes(q) ||
          u.institution.toLowerCase().includes(q)
      )
      .map(u => ({ ...u, applications: this.store.applications().filter(a => a.studentId === u.id).length }));
  });

  open(u: User) {
    this.error.set('');
    this.selected.set(u);
  }

  async downloadCv(u: User) {
    this.error.set('');
    try {
      await this.store.downloadCv(u.id, u.cvFileName);
    } catch {
      this.error.set('This CV file is not available on the server.');
    }
  }

  applicationsOf(u: User) {
    return this.store
      .applications()
      .filter(a => a.studentId === u.id)
      .map(a => ({ ...a, opportunity: this.store.getOpportunityView(a.opportunityId) }));
  }
}
