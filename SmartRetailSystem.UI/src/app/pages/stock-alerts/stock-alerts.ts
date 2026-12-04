
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { InventoryItem, InventoryService } from '../../services/inventory.service';
import { Product, ProductService } from '../../services/product.service';

@Component({
  selector: 'app-stock-alerts',
  imports: [],
  templateUrl: './stock-alerts.html',
  styleUrl: './stock-alerts.css',
})
export class StockAlerts implements OnInit {

  inventory: InventoryItem[] = [];
  products: Product[] = [];

  loading = true;
  errorMessage = '';

  constructor(
    private inventoryService: InventoryService,
    private productService: ProductService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit() {
    this.loadAlerts();
  }

  loadAlerts() {
    this.loading = true;
    this.errorMessage = '';

    this.productService.getProducts().subscribe({
      next: (products) => {
        this.products = products;

        this.inventoryService.getInventory().subscribe({
          next: (data) => {
            this.inventory = data;
            this.loading = false;
            this.cdr.detectChanges();
          },
          error: (error) => {
            console.error(error);
            this.errorMessage = 'Unable to load stock alerts.';
            this.loading = false;
            this.cdr.detectChanges();
          }
        });
      },
      error: (error) => {
        console.error(error);
        this.errorMessage = 'Unable to load products.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  getProductName(productId: number) {
    return this.products.find(
      product => product.productId === productId
    )?.productName ?? 'Unknown Product';
  }

  get lowStockItems() {
    return this.inventory.filter(
      item => item.quantity > 0 &&
        item.quantity <= item.reorderLevel
    );
  }

  get outOfStockItems() {
    return this.inventory.filter(
      item => item.quantity === 0
    );
  }

  get totalAlerts() {
    return this.lowStockItems.length + this.outOfStockItems.length;
  }
}
