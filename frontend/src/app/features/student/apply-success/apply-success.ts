import { DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-apply-success',
  imports: [RouterLink, DatePipe],
  templateUrl: './apply-success.html',
  styleUrl: './apply-success.css'
})
export class ApplySuccess {
  private store = inject(StoreService);
  private auth = inject(AuthService);
  private id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  /** Only the owner of the application can see its confirmation. */
  application = computed(() => {
    const a = this.store.applications().find(x => x.id === this.id);
    return a && a.studentId === this.auth.user()?.id ? a : undefined;
  });

  opportunity = computed(() => {
    const a = this.application();
    return a ? this.store.getOpportunityView(a.opportunityId) : undefined;
  });
}
