import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { apiError } from '../../../core/api-error';
import { StoreService } from '../../../core/store.service';

const MIN_LETTER = 30;
/** Size of COVER_LETTER in the database. It counts bytes: an Arabic letter takes two. */
const MAX_LETTER_BYTES = 1000;

@Component({
  selector: 'app-apply',
  imports: [FormsModule, RouterLink, DatePipe],
  templateUrl: './apply.html',
  styleUrl: './apply.css'
})
export class Apply {
  private store = inject(StoreService);
  private auth = inject(AuthService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  readonly minLetter = MIN_LETTER;
  private id = Number(this.route.snapshot.paramMap.get('id'));

  opportunity = computed(() => this.store.getOpportunityView(this.id));
  student = this.auth.user;

  alreadyApplied = computed(() => {
    const user = this.auth.user();
    this.store.applications();
    return !!user && this.store.hasApplied(user.id, this.id);
  });

  /** Same rules as the details page, enforced again here so the URL cannot be used to bypass them. */
  blockedReason = computed(() => {
    const o = this.opportunity();
    if (!o || o.status === 'Draft') return 'This opportunity does not exist.';
    if (o.status === 'Closed') return 'This opportunity is closed and no longer accepts applications.';
    if (o.expired) return 'The application deadline for this opportunity has passed.';
    return '';
  });

  coverLetter = '';
  error = signal('');

  saving = signal(false);

  async submit() {
    if (this.saving()) return;
    const user = this.auth.user();
    if (!user || this.blockedReason()) return;

    if (this.alreadyApplied()) {
      this.error.set('You have already applied to this opportunity.');
      return;
    }

    const letter = this.coverLetter.trim();
    if (!letter) {
      this.error.set('Please write a cover letter or application message.');
      return;
    }
    if (letter.length < MIN_LETTER) {
      this.error.set(`Your message is too short. Please write at least ${MIN_LETTER} characters.`);
      return;
    }

    if (new TextEncoder().encode(letter).length > MAX_LETTER_BYTES) {
      this.error.set('Your message is too long. Please shorten it (about 1000 English or 500 Arabic characters).');
      return;
    }

    this.error.set('');
    this.saving.set(true);
    try {
      const id = await this.store.addApplication(this.id, letter);
      this.router.navigate(['/application-submitted', id]);
    } catch (e) {
      this.error.set(apiError(e));
    } finally {
      this.saving.set(false);
    }
  }
}
