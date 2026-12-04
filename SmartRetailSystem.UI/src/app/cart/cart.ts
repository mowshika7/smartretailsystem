
import { Component, OnInit } from '@angular/core';

interface CartItem {
  id: number;
  name: string;
  category: string;
  price: number;
  tag: string;
  image: string;
  description: string;
  quantity: number;
}

@Component({
  selector: 'app-cart',
  standalone: false,
  styleUrl: './cart.css',
  templateUrl: './cart.html',
})
export class Cart implements OnInit {

  cartItems: CartItem[] = [];

  ngOnInit(): void {
    this.loadCart();
  }

  // Load cart items from LocalStorage
  loadCart(): void {
    this.cartItems = JSON.parse(
      localStorage.getItem('smartRetailCart') || '[]'
    );
  }

  // Increase product quantity
  increaseQuantity(item: CartItem): void {
    item.quantity++;
    this.saveCart();
  }

  // Decrease product quantity
  decreaseQuantity(item: CartItem): void {
    if (item.quantity > 1) {
      item.quantity--;
      this.saveCart();
    } else {
      this.removeItem(item);
    }
  }

  // Remove product from cart
  removeItem(item: CartItem): void {
    this.cartItems = this.cartItems.filter(
      product => product.id !== item.id
    );

    this.saveCart();
  }

  // Calculate total number of items
  get totalItems(): number {
    return this.cartItems.reduce(
      (total, item) => total + item.quantity,
      0
    );
  }

  // Calculate total amount
  get totalAmount(): number {
    return this.cartItems.reduce(
      (total, item) => total + item.price * item.quantity,
      0
    );
  }

  // Save updated cart
  saveCart(): void {
    localStorage.setItem(
      'smartRetailCart',
      JSON.stringify(this.cartItems)
    );
  }

  // Clear entire cart
  clearCart(): void {
    this.cartItems = [];
    this.saveCart();
  }
}

