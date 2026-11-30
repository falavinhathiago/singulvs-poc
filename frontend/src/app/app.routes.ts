import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', title: 'Início', loadComponent: () => import('./pages/home/home.component').then(m => m.HomeComponent) },
  { path: 'pedidos', title: 'Pedidos', loadComponent: () => import('./pages/orders/orders.component').then(m => m.OrdersComponent) },
  { path: 'estoque', title: 'Estoque', loadComponent: () => import('./pages/stock/stock.component').then(m => m.StockComponent) },
  { path: 'producao', title: 'Produção', loadComponent: () => import('./pages/production/production.component').then(m => m.ProductionComponent) },
  { path: '**', redirectTo: '' }
];
