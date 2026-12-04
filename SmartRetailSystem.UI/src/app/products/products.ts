
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ApiService } from '../services/api';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
interface BackendProduct {
  productId: number;
  productName: string;
  categoryId: number;
  supplierId: number;
  price: number;
  barcode: string | null;
  description: string | null;
}

interface Product {
  id: number;
  name: string;
  category: string;
  price: number;
  tag: string;
  image: string;
  description: string;
  quantity?: number;
}

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, FormsModule],
  styleUrl: './products.css',
  templateUrl: './products.html',
})
export class Products implements OnInit {
  products: Product[] = [];

  searchText = '';
  selectedCategory = '';
  sortOption = '';

  loading = false;
  errorMessage = '';

  constructor(
    private apiService: ApiService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;
    this.errorMessage = '';

    this.apiService.getProducts().subscribe({
      next: (data: BackendProduct[]) => {
        console.log('API DATA RECEIVED:', data);

        if (!Array.isArray(data)) {
          this.errorMessage = 'Invalid product data received.';
          this.loading = false;
          this.cdr.detectChanges();
          return;
        }

        this.products = data.map(item => ({
          id: item.productId,
          name: item.productName,
          category: 'Category ' + item.categoryId,
          price: item.price,
          tag: 'Database Product',
          image: this.getProductImage(item.categoryId),
          description: item.description || 'No description available'
        }));

        this.loading = false;
        this.cdr.detectChanges();

        console.log('Products displayed:', this.products.length);
      },

      error: (error: unknown) => {
        console.error('Products API Error:', error);

        this.errorMessage = 'Unable to load products. Please try again.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  getProductImage(categoryId: number): string {
    switch (categoryId) {
      case 1:
        return '🛒';
      case 2:
        return '🎧';
      case 3:
        return '👕';
      default:
        return '📦';
    }
  }

  get categories(): string[] {
    return [...new Set(this.products.map(product => product.category))];
  }

  get filteredProducts(): Product[] {
    let result = this.products.filter(product => {
      const matchesSearch =
        product.name.toLowerCase().includes(this.searchText.toLowerCase());

      const matchesCategory =
        !this.selectedCategory ||
        product.category === this.selectedCategory;

      return matchesSearch && matchesCategory;
    });

    if (this.sortOption === 'lowToHigh') {
      result = [...result].sort((a, b) => a.price - b.price);
    } else if (this.sortOption === 'highToLow') {
      result = [...result].sort((a, b) => b.price - a.price);
    }

    return result;
  }

  addToCart(product: Product): void {
    const cart: Product[] = JSON.parse(
      localStorage.getItem('smartRetailCart') || '[]'
    );

    const existingProduct = cart.find(item => item.id === product.id);

    if (existingProduct) {
      existingProduct.quantity = (existingProduct.quantity || 1) + 1;
    } else {
      cart.push({ ...product, quantity: 1 });
    }

    localStorage.setItem('smartRetailCart', JSON.stringify(cart));

    alert(product.name + ' added to cart!');
  }
}

