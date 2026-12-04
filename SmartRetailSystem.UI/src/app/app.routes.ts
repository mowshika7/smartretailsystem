import { Routes } from '@angular/router';

// Admin components
import { Login } from './pages/login/login';
import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';
import { StaffManagement } from './pages/staff-management/staff-management';
import { Attendance } from './pages/attendance/attendance';
import { Reports } from './pages/reports/reports';
import { AdminSettings } from './pages/admin-settings/admin-settings';
import { ProductsInventory } from './pages/products-inventory/products-inventory';
import { SalesOrders } from './pages/sales-orders/sales-orders';

// Customer layout and components
import { CustomerLayout } from './layout/customer-layout/customer-layout';
import { Home } from './home/home';
import { Products } from './products/products';
import { Cart } from './cart/cart';
import { Checkout } from './checkout/checkout';
import { Orders } from './orders/orders';
import { Payments } from './payments/payments';
import { Refunds } from './refunds/refunds';
import { Profile } from './profile/profile';

export const routes: Routes = [

  // Admin routes
  { path: 'login', component: Login },
  { path: 'admin', component: AdminDashboard },
  { path: 'admin/staff', component: StaffManagement },
  { path: 'admin/attendance', component: Attendance },
  { path: 'admin/products', component: ProductsInventory },
  { path: 'admin/orders', component: SalesOrders },
  { path: 'admin/reports', component: Reports },
  { path: 'admin/settings', component: AdminSettings },

  // Customer routes
  {
    path: '',
    component: CustomerLayout,
    children: [
      { path: 'Home', component: Home },
      { path: 'products', component: Products },
      { path: 'cart', component: Cart },
      { path: 'checkout', component: Checkout },
      { path: 'orders', component: Orders },
      { path: 'payments', component: Payments },
      { path: 'refunds', component: Refunds },
      { path: 'profile', component: Profile }
    ]
  },

  // Default route
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
