import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-opportunities-list',
  imports: [FormsModule, RouterLink, DatePipe],
  templateUrl: './opportunities-list.html',
  styleUrl: './opportunities-list.css'
})
export class OpportunitiesList {
  private store = inject(StoreService);
  private route = inject(ActivatedRoute);

  searchText = signal(this.route.snapshot.queryParamMap.get('q') ?? '');
  selectedField = signal('');
  selectedLocation = signal('');
  selectedType = signal('');

  types = computed(() => this.store.types().map(t => t.name));

  /** Students never see drafts. Closed/expired ones stay visible but are clearly marked. */
  private all = computed(() =>
    this.store
      .opportunities()
      .filter(o => o.status !== 'Draft')
      .map(o => this.store.toView(o))
  );

  fields = computed(() => this.store.categories().map(c => c.name));
  locations = computed(() => [...new Set(this.all().map(o => o.location))].sort());

  filteredOpportunities = computed(() => {
    const search = this.searchText().trim().toLowerCase();
    return this.all()
      .filter(o => {
        const matchesSearch =
          !search ||
          o.title.toLowerCase().includes(search) ||
          o.companyName.toLowerCase().includes(search);
        return (
          matchesSearch &&
          (!this.selectedField() || o.categoryName === this.selectedField()) &&
          (!this.selectedLocation() || o.location === this.selectedLocation()) &&
          (!this.selectedType() || o.type === this.selectedType())
        );
      })
      .sort((a, b) => Number(b.open) - Number(a.open) || a.deadline.localeCompare(b.deadline));
  });

  clearFilters() {
    this.searchText.set('');
    this.selectedField.set('');
    this.selectedLocation.set('');
    this.selectedType.set('');
  }
}
