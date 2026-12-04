
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { InventoryItem, InventoryService } from '../../services/inventory.service';
import { Product, ProductService } from '../../services/product.service';

@Component({
  selector: 'app-inventory',
  imports: [FormsModule, DatePipe],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css',
})
export class Inventory implements OnInit {

  inventory: InventoryItem[] = [];
  products: Product[] = [];

  loading = true;
  errorMessage = '';
  successMessage = '';

  searchText = '';
  selectedStatus = 'All';

  editingProductId: number | null = null;
  editedQuantity: number | null = null;
  saving = false;

  constructor(
    private inventoryService: InventoryService,
    private productService: ProductService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit() {
    this.loadData();
  }

  loadData() {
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
            this.errorMessage = 'Unable to load inventory.';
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

  get lowStockCount() {
    return this.inventory.filter(
      item => item.quantity > 0 &&
        item.quantity <= item.reorderLevel
    ).length;
  }

  get outOfStockCount() {
    return this.inventory.filter(
      item => item.quantity === 0
    ).length;
  }

  getProductName(productId: number) {
    return this.products.find(
      product => product.productId === productId
    )?.productName ?? 'Unknown Product';
  }

  getStockStatus(quantity: number, reorderLevel: number) {
    if (quantity === 0) return 'Out of Stock';
    if (quantity <= reorderLevel) return 'Low Stock';
    return 'In Stock';
  }

  get filteredInventory() {
    return this.inventory.filter(item => {
      const productName = this.getProductName(item.productId).toLowerCase();
      const matchesSearch = productName.includes(this.searchText.toLowerCase());

      const status = this.getStockStatus(item.quantity, item.reorderLevel);
      const matchesStatus =
        this.selectedStatus === 'All' ||
        status === this.selectedStatus;

      return matchesSearch && matchesStatus;
    });
  }

  startEdit(item: InventoryItem) {
    this.editingProductId = item.productId;
    this.editedQuantity = item.quantity;
    this.errorMessage = '';
    this.successMessage = '';
  }

  cancelEdit() {
    this.editingProductId = null;
    this.editedQuantity = null;
  }

  saveQuantity(item: InventoryItem) {
    if (
      this.editedQuantity === null ||
      !Number.isInteger(this.editedQuantity) ||
      this.editedQuantity < 0
    ) {
      this.errorMessage = 'Enter a valid non-negative whole number.';
      return;
    }

    this.saving = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.inventoryService.updateInventory(
      item.productId,
      this.editedQuantity
    ).subscribe({
      next: () => {
        this.successMessage = 'Stock quantity updated successfully!';
        this.editingProductId = null;
        this.editedQuantity = null;
        this.saving = false;
        this.loadData();
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Update Inventory Error:', error);
        this.errorMessage = 'Unable to update stock quantity.';
        this.saving = false;
        this.cdr.detectChanges();
      }
    });
  }
}
