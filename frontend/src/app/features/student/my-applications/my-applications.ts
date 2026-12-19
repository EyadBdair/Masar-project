import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { APPLICATION_STATUSES, ApplicationStatus } from '../../../core/models';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-my-applications',
  imports: [RouterLink, DatePipe],
  templateUrl: './my-applications.html',
  styleUrl: './my-applications.css'
})
export class MyApplications {
  private store = inject(StoreService);
  private auth = inject(AuthService);

  readonly statuses = APPLICATION_STATUSES;
  selectedFilter = signal<'All' | ApplicationStatus>('All');

  /** Only the logged-in student's own applications, newest first. */
  applications = computed(() => {
    const user = this.auth.user();
    return this.store
      .applications()
      .filter(a => a.studentId === user?.id)
      .map(a => ({ ...a, opportunity: this.store.getOpportunityView(a.opportunityId) }))
      .sort((a, b) => b.submittedAt.localeCompare(a.submittedAt));
  });

  filtered = computed(() =>
    this.selectedFilter() === 'All'
      ? this.applications()
      : this.applications().filter(a => a.status === this.selectedFilter())
  );

  count(status: ApplicationStatus) {
    return this.applications().filter(a => a.status === status).length;
  }

  statusClass(status: string) {
    return 'status status-' + status.toLowerCase().replace(' ', '-');
  }
}
