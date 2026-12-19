import { DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-application-details',
  imports: [RouterLink, DatePipe],
  templateUrl: './application-details.html',
  styleUrl: './application-details.css'
})
export class ApplicationDetails {
  private store = inject(StoreService);
  private auth = inject(AuthService);
  private id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  /** A student can only open their own applications. */
  application = computed(() => {
    const a = this.store.applications().find(x => x.id === this.id);
    return a && a.studentId === this.auth.user()?.id ? a : undefined;
  });

  opportunity = computed(() => {
    const a = this.application();
    return a ? this.store.getOpportunityView(a.opportunityId) : undefined;
  });

  statusClass(status: string) {
    return 'status status-' + status.toLowerCase().replace(' ', '-');
  }
}
