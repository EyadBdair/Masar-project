import { DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { StoreService } from '../../core/store.service';

@Component({
  selector: 'app-home',
  imports: [RouterLink, FormsModule, DatePipe],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {
  private store = inject(StoreService);
  private router = inject(Router);
  auth = inject(AuthService);

  searchText = '';

  /** Featured = the 3 open opportunities with the nearest deadline. */
  featured = computed(() =>
    this.store
      .opportunities()
      .map(o => this.store.toView(o))
      .filter(o => o.open)
      .sort((a, b) => a.deadline.localeCompare(b.deadline))
      .slice(0, 3)
  );

  stats = this.store.stats;

  search() {
    const q = this.searchText.trim();
    this.router.navigate(['/opportunities'], { queryParams: q ? { q } : {} });
  }
}
