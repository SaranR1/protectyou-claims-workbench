
import { Routes } from '@angular/router';
import { MainLayout } from './layout/main-layout/main-layout';
export const routes: Routes = [
  {
    path: '',
    component: MainLayout,
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./pages/dashboard/dashboard')
            .then(m => m.Dashboard)
      },
      {
        path: 'claims',
        loadComponent: () =>
          import('./pages/claims/claims')
            .then(m => m.Claims)
      },
      {
        path: 'claims/:id',
        loadComponent: () =>
          import('./pages/claim-details/claim-details')
            .then(m => m.ClaimDetails)
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'dashboard'
  }
];
