import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Opportunity } from '../../../core/models';
import { apiError } from '../../../core/api-error';
import { StoreService } from '../../../core/store.service';

interface OppForm {
  id?: number;
  title: string;
  companyId: number;
  categoryId: number;
  location: string;
  typeId: number;
  duration: string;
  deadline: string;
  description: string;
  skills: string;
  qualifications: string;
}

@Component({
  selector: 'app-manage-opportunities',
  imports: [FormsModule, DatePipe],
  templateUrl: './manage-opportunities.html'
})
export class ManageOpportunities {
  store = inject(StoreService);

  search = signal('');
  statusFilter = signal('');
  showForm = signal(false);
  error = signal('');
  notice = signal('');
  pageError = signal('');
  saving = signal(false);
  form: OppForm = this.blank();

  rows = computed(() => {
    const q = this.search().trim().toLowerCase();
    return this.store
      .opportunities()
      .map(o => this.store.toView(o))
      .filter(o => !q || o.title.toLowerCase().includes(q) || o.companyName.toLowerCase().includes(q))
      .filter(o => !this.statusFilter() || o.status === this.statusFilter())
      .sort((a, b) => b.id - a.id);
  });

  private blank(): OppForm {
    return {
      title: '', companyId: 0, categoryId: 0, location: '', typeId: this.store.types()[0]?.id ?? 0,
      duration: '', deadline: '', description: '', skills: '', qualifications: ''
    };
  }

  openAdd() {
    this.form = this.blank();
    this.error.set('');
    this.showForm.set(true);
  }

  openEdit(id: number) {
    const o = this.store.opportunities().find(x => x.id === id);
    if (!o) return;
    this.form = {
      id: o.id, title: o.title, companyId: o.companyId, categoryId: o.categoryId,
      location: o.location, typeId: o.typeId, duration: o.duration, deadline: o.deadline,
      description: o.description, skills: o.skills.join(', '), qualifications: o.qualifications.join('\n')
    };
    this.error.set('');
    this.showForm.set(true);
  }

  closeForm() {
    this.showForm.set(false);
  }

  async save() {
    const f = this.form;
    if (
      !f.title.trim() || !f.companyId || !f.categoryId || !f.typeId || !f.location.trim() ||
      !f.duration.trim() || !f.deadline || !f.description.trim()
    ) {
      this.error.set('Please fill in all required fields (title, company, field, type, location, duration, deadline, description).');
      return;
    }

    const existing = f.id ? this.store.opportunities().find(o => o.id === f.id) : undefined;
    const data: Omit<Opportunity, 'id' | 'type'> & { id?: number } = {
      id: f.id,
      title: f.title.trim(),
      companyId: Number(f.companyId),
      categoryId: Number(f.categoryId),
      location: f.location.trim(),
      typeId: Number(f.typeId),
      duration: f.duration.trim(),
      deadline: f.deadline,
      description: f.description.trim(),
      skills: f.skills.split(',').map(s => s.trim()).filter(Boolean),
      qualifications: f.qualifications.split('\n').map(s => s.trim()).filter(Boolean),
      // New opportunities start as Draft until the admin publishes them.
      status: existing?.status ?? 'Draft'
    };
    this.saving.set(true);
    try {
      await this.store.saveOpportunity(data);
      this.showForm.set(false);
      this.pageError.set('');
      this.notice.set(f.id ? 'Opportunity updated.' : 'Opportunity added as a draft. Publish it to make it visible to students.');
    } catch (e) {
      this.error.set(apiError(e));
    } finally {
      this.saving.set(false);
    }
  }

  /** Runs an action started from the table and reports the result above it. */
  private async run(action: Promise<void>, done: string) {
    this.notice.set('');
    this.pageError.set('');
    try {
      await action;
      this.notice.set(done);
    } catch (e) {
      this.pageError.set(apiError(e));
    }
  }

  publish(id: number) {
    this.run(this.store.setOpportunityStatus(id, 'Published'), 'Opportunity published.');
  }

  close(id: number) {
    this.run(this.store.setOpportunityStatus(id, 'Closed'), 'Opportunity closed. Students can no longer apply.');
  }

  remove(id: number, title: string) {
    const count = this.store.applications().filter(a => a.opportunityId === id).length;
    const extra = count ? `\n\nThis will also delete ${count} application(s) submitted to it.` : '';
    if (confirm(`Delete "${title}"?${extra}`)) {
      this.run(this.store.deleteOpportunity(id), 'Opportunity deleted.');
    }
  }

  statusClass(status: string) {
    return 'status status-' + status.toLowerCase();
  }
}
