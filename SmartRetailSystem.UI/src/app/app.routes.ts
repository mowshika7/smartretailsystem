
import { Routes } from '@angular/router';

import { Login } from './pages/login/login';
import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';
import { StaffManagement } from './pages/staff-management/staff-management';
import { Attendance } from './pages/attendance/attendance';
import { Reports } from './pages/reports/reports';
import { AdminSettings } from './pages/admin-settings/admin-settings';
import { ProductsInventory } from './pages/products-inventory/products-inventory';
import { SalesOrders } from './pages/sales-orders/sales-orders';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'admin', component: AdminDashboard },
  { path: 'admin/staff', component: StaffManagement },
  { path: 'admin/attendance', component: Attendance },
  { path: 'admin/products', component: ProductsInventory },
  { path: 'admin/orders', component: SalesOrders },
  { path: 'admin/reports', component: Reports },
  { path: 'admin/settings', component: AdminSettings },

  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
