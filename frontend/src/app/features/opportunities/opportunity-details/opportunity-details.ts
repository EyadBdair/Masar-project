import { DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import { AuthService } from '../../../core/auth.service';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-opportunity-details',
  imports: [RouterLink, DatePipe],
  templateUrl: './opportunity-details.html',
  styleUrl: './opportunity-details.css'
})
export class OpportunityDetails {
  private store = inject(StoreService);
  private route = inject(ActivatedRoute);
  auth = inject(AuthService);

  private id = toSignal(this.route.paramMap.pipe(map(p => Number(p.get('id')))), {
    initialValue: Number(this.route.snapshot.paramMap.get('id'))
  });

  /** Drafts are not public: students only see published / closed opportunities. */
  opportunity = computed(() => {
    this.store.opportunities();
    const o = this.store.getOpportunityView(this.id());
    if (!o) return undefined;
    return o.status === 'Draft' && !this.auth.isAdmin() ? undefined : o;
  });

  alreadyApplied = computed(() => {
    const user = this.auth.user();
    this.store.applications();
    return !!user && this.store.hasApplied(user.id, this.id());
  });

  /** Why applying is not possible right now (empty string = student can apply). */
  blockedReason = computed(() => {
    const o = this.opportunity();
    if (!o) return '';
    if (o.status === 'Closed') return 'This opportunity is closed and no longer accepts applications.';
    if (o.status === 'Draft') return 'This opportunity has not been published yet.';
    if (o.expired) return 'The application deadline for this opportunity has passed.';
    return '';
  });

  typeLabel = computed(() =>
    this.opportunity()?.type === 'Training' ? 'TRAINING PROGRAM' : 'INTERNSHIP OPPORTUNITY'
  );
}
