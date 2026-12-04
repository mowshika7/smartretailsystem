
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
interface Order {
  id: string;
  date: string;
  items: string[];
  amount: number;
  status: string;
  paymentStatus: string;
}

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule],
  styleUrl: './orders.css',
  templateUrl: './orders.html',
})
export class Orders {

  orders: Order[] = [
    {
      id: 'ORD1001',
      date: '02 Dec 2026',
      items: ['Wireless Headphones', 'Smart Watch'],
      amount: 3798,
      status: 'Delivered',
      paymentStatus: 'Paid'
    },
    {
      id: 'ORD1002',
      date: '28 Nov 2026',
      items: ['Casual Sneakers'],
      amount: 1899,
      status: 'Shipped',
      paymentStatus: 'Paid'
    },
    {
      id: 'ORD1003',
      date: '25 Nov 2026',
      items: ['Travel Backpack'],
      amount: 999,
      status: 'Processing',
      paymentStatus: 'Pending'
    }
  ];

  get totalOrders(): number {
    return this.orders.length;
  }

  get deliveredOrders(): number {
    return this.orders.filter(
      order => order.status === 'Delivered'
    ).length;
  }

  get pendingOrders(): number {
    return this.orders.filter(
      order => order.status === 'Processing' ||
               order.status === 'Shipped'
    ).length;
  }
}
