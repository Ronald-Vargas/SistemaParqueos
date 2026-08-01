import { Routes } from '@angular/router';
import { authGuard } from './auth.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full',
  },
  {
    path: 'login',
    loadComponent: () => import('./pages/login/login.page').then( m => m.LoginPage)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/dashboard/dashboard.page').then( m => m.DashboardPage)
  },
  {
    path: 'clientes',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/clientes/clientes.page').then( m => m.ClientesPage)
  },
  {
    path: 'vehiculos',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/vehiculos/vehiculos.page').then( m => m.VehiculosPage)
  },
  {
    path: 'parqueos',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/parqueos/parqueos.page').then( m => m.ParqueosPage)
  },
  {
    path: 'ingresos',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/ingresos/ingresos.page').then( m => m.IngresosPage)
  },
  {
    path: 'facturas',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/facturas/facturas.page').then( m => m.FacturasPage)
  },
];
