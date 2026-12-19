import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-admin-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="admin-shell">
      <nav class="admin-nav" aria-label="Admin navigation">
        <a routerLink="/admin" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Dashboard</a>
        <a routerLink="/admin/opportunities" routerLinkActive="active">Opportunities</a>
        <a routerLink="/admin/companies" routerLinkActive="active">Companies</a>
        <a routerLink="/admin/applications" routerLinkActive="active">Applications</a>
        <a routerLink="/admin/students" routerLinkActive="active">Students</a>
        <a routerLink="/admin/categories" routerLinkActive="active">Categories</a>
      </nav>
      <main class="admin-main"><router-outlet></router-outlet></main>
    </div>
  `,
  styles: `
    :host { display: block; background: #f5f7fb; min-height: calc(100vh - 76px); }
    .admin-nav { display: flex; gap: 6px; flex-wrap: wrap; background: #fff; padding: 12px 7%; border-bottom: 1px solid #e9edf5; font-family: Arial, sans-serif; }
    .admin-nav a { padding: 9px 16px; border-radius: 8px; color: #536176; font-weight: 700; font-size: 14px; text-decoration: none; }
    .admin-nav a:hover { background: #f0f5ff; color: #3478f6; }
    .admin-nav a.active { background: #3478f6; color: #fff; }
    .admin-main { max-width: 1250px; margin: auto; padding: 36px 7% 60px; }
  `
})
export class AdminLayout {}
