
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
interface Payment {
  transactionId: string;
  orderId: string;
  date: string;
  method: string;
  amount: number;
  status: string;
}

@Component({
  selector: 'app-payments',
  standalone: true,
  imports: [CommonModule],
  styleUrl: './payments.css',
  templateUrl: './payments.html',
})
export class Payments {

  payments: Payment[] = [
    {
      transactionId: 'TXN5001',
      orderId: 'ORD1001',
      date: '02 Dec 2026',
      method: 'UPI',
      amount: 3798,
      status: 'Successful'
    },
    {
      transactionId: 'TXN5002',
      orderId: 'ORD1002',
      date: '28 Nov 2026',
      method: 'Credit Card',
      amount: 1899,
      status: 'Successful'
    },
    {
      transactionId: 'TXN5003',
      orderId: 'ORD1003',
      date: '25 Nov 2026',
      method: 'Net Banking',
      amount: 999,
      status: 'Pending'
    }
  ];

  get totalPayments(): number {
    return this.payments.length;
  }

  get successfulPayments(): number {
    return this.payments.filter(
      payment => payment.status === 'Successful'
    ).length;
  }

  get totalAmount(): number {
    return this.payments
      .filter(payment => payment.status === 'Successful')
      .reduce((total, payment) => total + payment.amount, 0);
  }
}
