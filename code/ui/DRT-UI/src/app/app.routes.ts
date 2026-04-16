import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

/**
 * Application Routes
 * Defines all routes for the application with lazy loading
 */
export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/pages/login-page/login-page.component')
      .then(m => m.LoginPageComponent)
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./features/dashboard/pages/dashboard-page/dashboard-page.component')
      .then(m => m.DashboardPageComponent),
    canActivate: [authGuard]
  },
  {
    path: 'management',
    loadComponent: () => import('./features/management/pages/management-page/management-page.component')
      .then(m => m.ManagementPageComponent),
    canActivate: [authGuard]
  },
  {
    path: 'reports',
    loadComponent: () => import('./features/reports/pages/reports-page/reports-page.component')
      .then(m => m.ReportsPageComponent),
    canActivate: [authGuard]
  },
  {
    path: 'profile',
    loadComponent: () => import('./features/profile/pages/profile-page/profile-page.component')
      .then(m => m.ProfilePageComponent),
    canActivate: [authGuard]
  },
  {
    path: 'settings',
    loadComponent: () => import('./features/settings/pages/settings-page/settings-page.component')
      .then(m => m.SettingsPageComponent),
    canActivate: [authGuard]
  },
  {
    path: '**',
    loadComponent: () => import('./features/error/pages/not-found-page/not-found-page.component')
      .then(m => m.NotFoundPageComponent)
  }
];
