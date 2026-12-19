import { Routes } from '@angular/router';
import { adminGuard, guestGuard, studentGuard } from './core/guards';

export const routes: Routes = [
  // ---------- Public ----------
  {
    path: '',
    loadComponent: () => import('./features/home/home').then(m => m.Home)
  },
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/login/login').then(m => m.Login)
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/register/register').then(m => m.Register)
  },
  {
    path: 'opportunities',
    loadComponent: () =>
      import('./features/opportunities/opportunities-list/opportunities-list').then(
        m => m.OpportunitiesList
      )
  },
  {
    path: 'opportunity/:id',
    loadComponent: () =>
      import('./features/opportunities/opportunity-details/opportunity-details').then(
        m => m.OpportunityDetails
      )
  },

  // ---------- Student only ----------
  {
    path: 'profile',
    canActivate: [studentGuard],
    loadComponent: () => import('./features/student/profile/profile').then(m => m.Profile)
  },
  {
    path: 'apply/:id',
    canActivate: [studentGuard],
    loadComponent: () => import('./features/student/apply/apply').then(m => m.Apply)
  },
  {
    path: 'application-submitted/:id',
    canActivate: [studentGuard],
    loadComponent: () =>
      import('./features/student/apply-success/apply-success').then(m => m.ApplySuccess)
  },
  {
    path: 'my-applications',
    canActivate: [studentGuard],
    loadComponent: () =>
      import('./features/student/my-applications/my-applications').then(m => m.MyApplications)
  },
  {
    path: 'my-applications/:id',
    canActivate: [studentGuard],
    loadComponent: () =>
      import('./features/student/application-details/application-details').then(
        m => m.ApplicationDetails
      )
  },

  // ---------- Admin only ----------
  {
    path: 'admin',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/admin-layout/admin-layout').then(m => m.AdminLayout),
    children: [
      {
        path: '',
        loadComponent: () => import('./features/admin/dashboard/dashboard').then(m => m.Dashboard)
      },
      {
        path: 'opportunities',
        loadComponent: () =>
          import('./features/admin/manage-opportunities/manage-opportunities').then(
            m => m.ManageOpportunities
          )
      },
      {
        path: 'companies',
        loadComponent: () =>
          import('./features/admin/manage-companies/manage-companies').then(m => m.ManageCompanies)
      },
      {
        path: 'applications',
        loadComponent: () =>
          import('./features/admin/manage-applications/manage-applications').then(
            m => m.ManageApplications
          )
      },
      {
        path: 'students',
        loadComponent: () =>
          import('./features/admin/manage-students/manage-students').then(m => m.ManageStudents)
      },
      {
        path: 'categories',
        loadComponent: () =>
          import('./features/admin/manage-categories/manage-categories').then(
            m => m.ManageCategories
          )
      }
    ]
  },

  { path: '**', redirectTo: '' }
];
