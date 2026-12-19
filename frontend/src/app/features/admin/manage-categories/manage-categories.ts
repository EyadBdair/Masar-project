import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { apiError } from '../../../core/api-error';
import { StoreService } from '../../../core/store.service';

@Component({
  selector: 'app-manage-categories',
  imports: [FormsModule],
  templateUrl: './manage-categories.html'
})
export class ManageCategories {
  store = inject(StoreService);

  showForm = signal(false);
  error = signal('');
  notice = signal('');
  pageError = signal('');
  saving = signal(false);
  form = { id: undefined as number | undefined, name: '', description: '' };

  usage(id: number) {
    return this.store.opportunities().filter(o => o.categoryId === id).length;
  }

  openAdd() {
    this.form = { id: undefined, name: '', description: '' };
    this.error.set('');
    this.showForm.set(true);
  }

  openEdit(id: number) {
    const c = this.store.categories().find(x => x.id === id);
    if (!c) return;
    this.form = { ...c };
    this.error.set('');
    this.showForm.set(true);
  }

  async save() {
    const name = this.form.name.trim();
    if (!name) {
      this.error.set('Category name is required.');
      return;
    }
    if (this.store.categories().some(c => c.id !== this.form.id && c.name.toLowerCase() === name.toLowerCase())) {
      this.error.set('A category with this name already exists.');
      return;
    }
    this.saving.set(true);
    try {
      await this.store.saveCategory({ ...this.form, name, description: this.form.description.trim() });
      this.showForm.set(false);
      this.pageError.set('');
      this.notice.set(this.form.id ? 'Category updated.' : 'Category added.');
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

  remove(id: number, name: string) {
    if (this.store.categoryInUse(id)) {
      alert(`"${name}" cannot be deleted because opportunities use it. Change those opportunities first.`);
      return;
    }
    if (confirm(`Delete category "${name}"?`)) {
      this.run(this.store.deleteCategory(id), 'Category deleted.');
    }
  }
}
