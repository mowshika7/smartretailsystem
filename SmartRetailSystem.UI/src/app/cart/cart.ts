import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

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
  standalone: true,
  imports: [CommonModule],
  styleUrl: './cart.css',
  templateUrl: './cart.html',
})
export class Cart implements OnInit {

  cartItems: CartItem[] = [];

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.cartItems = JSON.parse(
      localStorage.getItem('smartRetailCart') || '[]'
    );
  }

  increaseQuantity(item: CartItem): void {
    item.quantity++;
    this.saveCart();
  }

  decreaseQuantity(item: CartItem): void {
    if (item.quantity > 1) {
      item.quantity--;
      this.saveCart();
    } else {
      this.removeItem(item);
    }
  }

  removeItem(item: CartItem): void {
    this.cartItems = this.cartItems.filter(
      product => product.id !== item.id
    );
    this.saveCart();
  }

  get totalItems(): number {
    return this.cartItems.reduce(
      (total, item) => total + item.quantity,
      0
    );
  }

  get totalAmount(): number {
    return this.cartItems.reduce(
      (total, item) => total + item.price * item.quantity,
      0
    );
  }

  saveCart(): void {
    localStorage.setItem(
      'smartRetailCart',
      JSON.stringify(this.cartItems)
    );
  }

  clearCart(): void {
    this.cartItems = [];
    this.saveCart();
  }
}
