import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { APPLICATION_STATUSES, ApplicationStatus } from '../../../core/models';
import { apiError } from '../../../core/api-error';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-manage-applications',
  imports: [FormsModule, DatePipe],
  templateUrl: './manage-applications.html',
  styleUrl: './manage-applications.css'
})
export class ManageApplications {
  private store = inject(StoreService);

  readonly statuses = APPLICATION_STATUSES;
  statusFilter = signal('');
  search = signal('');
  expandedId = signal<number | null>(null);
  notice = signal('');
  error = signal('');

  rows = computed(() => {
    const q = this.search().trim().toLowerCase();
    return this.store
      .applications()
      .map(a => ({
        ...a,
        student: this.store.getUser(a.studentId),
        opportunity: this.store.getOpportunityView(a.opportunityId)
      }))
      .filter(a => !this.statusFilter() || a.status === this.statusFilter())
      .filter(
        a =>
          !q ||
          a.student?.fullName.toLowerCase().includes(q) ||
          a.opportunity?.title.toLowerCase().includes(q) ||
          a.opportunity?.companyName.toLowerCase().includes(q)
      )
      .sort((a, b) => b.submittedAt.localeCompare(a.submittedAt));
  });

  toggle(id: number) {
    this.expandedId.set(this.expandedId() === id ? null : id);
  }

  async changeStatus(id: number, status: ApplicationStatus) {
    this.notice.set('');
    this.error.set('');
    try {
      await this.store.setApplicationStatus(id, status);
      this.notice.set(`Application #${id} marked as "${status}".`);
    } catch (e) {
      this.error.set(apiError(e));
      await this.store.refresh(); // puts the real status back in the list
    }
  }

  async downloadCv(userId: number, fileName: string) {
    this.error.set('');
    try {
      await this.store.downloadCv(userId, fileName);
    } catch {
      this.error.set('This CV file is not available on the server.');
    }
  }

  statusClass(status: string) {
    return 'status status-' + status.toLowerCase().replace(' ', '-');
  }
}
