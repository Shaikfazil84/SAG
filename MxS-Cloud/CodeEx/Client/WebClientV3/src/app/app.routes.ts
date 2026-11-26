import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { OktaAuthGuard } from '@okta/okta-angular';
import { confirmGuard } from './guard/confirm.guard';
import { mxsAuthGuard } from './guard/mxs-auth.guard';
import { environment } from 'src/environments/environment';
import { LoginCallbackComponent } from './pages/login-callback/login-callback.component';

export const routes: Routes = [
  { 
    path: '', 
    component: HomeComponent, 
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] }), 
    data: { title: 'Home' } 
  },
  { path: 'login/callback', component: LoginCallbackComponent },
  { path: 'unauthorized', loadComponent: () => import('./pages/unauthorized/unauthorized.component').then(m => m.UnauthorizedComponent), data: { title: 'Access Denied' } },
  {
    path: 'home',
    component: HomeComponent,
    data: { title: 'Home' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent),
    children: [
      { path: '', loadComponent: () => import('./pages/dashboard/i-user-dashboard/i-user-dashboard.component').then(m => m.InternalUserDashboardComponent) },
    ],
    data: { title: 'Dashboard' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'well-details/:pageId',
    loadComponent: () => import('./pages/well-details/well-details.component').then(m => m.WellDetailsComponent),
    children: [
      { path: '', loadComponent: () => import('./pages/well-details/i-user-well-details/i-user-well-details.component').then(m => m.InternalUsersWellDetailsComponent) },
    ],
    data: { title: 'Well Details' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'open-well/:wellId',
    loadComponent: () => import('./pages/open-well/open-well.component').then(m => m.OpenWellComponent),
    data: { title: 'Well Details' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'admin/pages',
    loadComponent: () => import('./pages/admin/admin.component').then(m => m.AdminComponent),
    data: { title: 'Admin' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'customer-report',
    loadComponent: () => import('./pages/customer-report/customer-report.component').then(m => m.CustomerReportComponent),
    data: { title: 'Customer Report' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'clear-state',
    loadComponent: () => import('./pages/admin/user-state-management/user-state-management.component').then(m => m.UserStateManagementComponent),
    data: { title: 'Clear State' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'observatory',
    loadComponent: () => import('./pages/observatory/charts/charts.component').then(m => m.ChartsComponent),
    data: { title: 'Observatory' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'workbench',
    loadComponent: () => import('./pages/workbench/workbench.component').then(m => m.WorkbenchComponent),
    data: { title: 'Work Bench' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'admin/query',
    loadComponent: () => import('./pages/admin/query/query.component').then(m => m.QueryComponent),
    data: { title: 'Admin - Query' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'admin/users',
    loadComponent: () => import('./pages/admin/users/users.component').then(m => m.UsersComponent),
    data: { title: 'Admin - Users' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'admin/mxsappusers',
    loadComponent: () => import('./pages/admin/mxsappusers/mxsappusers.component').then(m => m.MxsAppUsersComponent),
    data: { title: 'Admin - MaxSurvey Users' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'admin/logs',
    loadComponent: () => import('./pages/admin/logs/logs.component').then(m => m.LogsComponent),
    data: { title: 'Admin - Logs' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'multi-well-ifr1',
    loadComponent: () => import('./pages/well-details/i-user-well-details/multi-well-ifr1/multi-well-ifr1.component').then(m => m.MultiWellIfr1Component),
    data: { title: 'Multi Well' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  {
    path: 'ifs/:wellId',
    loadComponent: () => import('./pages/ifs/ifs.component').then(m => m.IfsComponent),
    data: { title: 'IFS' },
    canDeactivate: [confirmGuard],
    ...(environment.userauthentication ? { canActivate: [OktaAuthGuard, mxsAuthGuard] } : { canActivate: [mxsAuthGuard] })
  },
  // Wildcard route — must be last
  { path: '**', redirectTo: '' }
];  

