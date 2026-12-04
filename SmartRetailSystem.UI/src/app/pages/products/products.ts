
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  Product,
  ProductRequest,
  ProductService
} from '../../services/product.service';

import {
  Category,
  CategoryService
} from '../../services/category.service';

import {
  Supplier,
  SupplierService
} from '../../services/supplier.service';

@Component({
  selector: 'app-products',
  imports: [FormsModule],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products implements OnInit {

  searchText = '';

  products: Product[] = [];
  categories: Category[] = [];
  suppliers: Supplier[] = [];

  loading = true;
  errorMessage = '';
  successMessage = '';

  showForm = false;
  editingProductId: number | null = null;
  saving = false;

  formProduct: ProductRequest = this.emptyProduct();

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService,
    private supplierService: SupplierService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit() {
    this.loadProducts();
    this.loadDropdowns();
  }

  emptyProduct(): ProductRequest {
    return {
      productName: '',
      categoryId: 0,
      supplierId: 0,
      price: 0,
      barcode: '',
      description: ''
    };
  }

  loadProducts() {
    this.loading = true;
    this.errorMessage = '';

    this.productService.getProducts().subscribe({
      next: (data) => {
        this.products = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Load products error:', error);
        this.errorMessage = 'Unable to load products.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadDropdowns() {
    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Category loading error:', error);
        this.errorMessage = 'Unable to load categories.';
        this.cdr.detectChanges();
      }
    });

    this.supplierService.getSuppliers().subscribe({
      next: (data) => {
        this.suppliers = data;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Supplier loading error:', error);
        this.cdr.detectChanges();
      }
    });
  }

  openAddForm() {
    this.editingProductId = null;
    this.formProduct = this.emptyProduct();
    this.showForm = true;
    this.errorMessage = '';
    this.successMessage = '';
  }

  editProduct(product: Product) {
    this.editingProductId = product.productId;

    this.formProduct = {
      productName: product.productName,
      categoryId: product.categoryId,
      supplierId: product.supplierId,
      price: product.price,
      barcode: product.barcode,
      description: product.description ?? ''
    };

    this.showForm = true;
    this.errorMessage = '';
    this.successMessage = '';
  }

  cancelForm() {
    this.showForm = false;
    this.editingProductId = null;
    this.formProduct = this.emptyProduct();
    this.errorMessage = '';
  }

  saveProduct() {
    if (
      !this.formProduct.productName.trim() ||
      this.formProduct.categoryId <= 0 ||
      this.formProduct.supplierId <= 0 ||
      this.formProduct.price <= 0 ||
      !this.formProduct.barcode.trim()
    ) {
      this.errorMessage = 'Please fill all required fields correctly.';
      return;
    }

    this.saving = true;
    this.errorMessage = '';
    this.successMessage = '';

    const isNewProduct = this.editingProductId === null;

    const request: ProductRequest = {
      ...this.formProduct,
      productName: this.formProduct.productName.trim(),
      barcode: this.formProduct.barcode.trim(),
      description: this.formProduct.description?.trim() ?? ''
    };

    const request$ = isNewProduct
      ? this.productService.addProduct(request)
      : this.productService.updateProduct(this.editingProductId!, request);

    request$.subscribe({
      next: () => {
        this.successMessage = isNewProduct
          ? 'Product added successfully!'
          : 'Product updated successfully!';

        this.showForm = false;
        this.editingProductId = null;
        this.formProduct = this.emptyProduct();
        this.saving = false;

        this.loadProducts();
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Save product error:', error);
        this.errorMessage =
          error.error?.title || 'Unable to save product. Please check the details.';
        this.saving = false;
        this.cdr.detectChanges();
      }
    });
  }

  deleteProduct(product: Product) {
    const confirmed = confirm(
      `Are you sure you want to delete ${product.productName}?`
    );

    if (!confirmed) return;

    this.errorMessage = '';
    this.successMessage = '';

    this.productService.deleteProduct(product.productId).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully!';
        this.loadProducts();
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Delete product error:', error);
        console.log('Status:', error.status);
        console.log('Response:', error.error);

        this.errorMessage =
          error.status === 0
            ? 'Unable to connect to server.'
            : `Delete failed. Status: ${error.status}`;

        this.cdr.detectChanges();
      }
    });
  }
  getCategoryName(categoryId: number): string {
    return this.categories.find(
      category => category.categoryId === categoryId
    )?.categoryName ?? 'Unknown';
  }

  getSupplierName(supplierId: number): string {
    return this.suppliers.find(
      supplier => supplier.supplierId === supplierId
    )?.supplierName ?? 'Unknown';
  }

  get filteredProducts() {
    return this.products.filter(product =>
      product.productName
        .toLowerCase()
        .includes(this.searchText.toLowerCase())
    );
  }
}
