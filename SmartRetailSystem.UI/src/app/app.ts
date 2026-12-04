
import { Component } from '@angular/core';
import { StaffDashboard } from './pages/staff-dashboard/staff-dashboard';
import { Products } from './pages/products/products';
import { Inventory } from './pages/inventory/inventory';
import { StockAlerts } from './pages/stock-alerts/stock-alerts';

@Component({
  selector: 'app-root',
  imports: [StaffDashboard, Products, Inventory, StockAlerts],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  selectedPage: 'dashboard' | 'products' | 'inventory' | 'stock-alerts' = 'dashboard';

  showPage(page: 'dashboard' | 'products' | 'inventory' | 'stock-alerts') {
    this.selectedPage = page;
  }
}
