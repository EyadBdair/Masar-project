import { DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, DatePipe],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard {
  private store = inject(StoreService);

  totalOpportunities = computed(() => this.store.opportunities().length);
  openOpportunities = computed(
    () => this.store.opportunities().filter(o => this.store.toView(o).open).length
  );
  totalStudents = computed(() => this.store.users().filter(u => u.role === 'Student').length);
  totalApplications = computed(() => this.store.applications().length);
  totalCompanies = computed(() => this.store.companies().length);

  recent = computed(() =>
    [...this.store.applications()]
      .sort((a, b) => b.submittedAt.localeCompare(a.submittedAt))
      .slice(0, 5)
      .map(a => ({
        ...a,
        student: this.store.getUser(a.studentId),
        opportunity: this.store.getOpportunityView(a.opportunityId)
      }))
  );

  statusClass(status: string) {
    return 'status status-' + status.toLowerCase().replace(' ', '-');
  }
}
