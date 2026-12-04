import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
interface Refund {
  refundId: string;
  orderId: string;
  requestDate: string;
  reason: string;
  amount: number;
  status: string;
}

@Component({
  selector: 'app-refunds',
  standalone: true,
  imports: [CommonModule],
  styleUrl: './refunds.css',
  templateUrl: './refunds.html',
})
export class Refunds {
  refunds: Refund[] = [
    {
      refundId: 'REF2001',
      orderId: 'ORD1001',
      requestDate: '03 Dec 2026',
      reason: 'Product damaged',
      amount: 1499,
      status: 'Approved'
    },
    {
      refundId: 'REF2002',
      orderId: 'ORD1002',
      requestDate: '02 Dec 2026',
      reason: 'Wrong product received',
      amount: 1899,
      status: 'Pending'
    },
    {
      refundId: 'REF2003',
      orderId: 'ORD1003',
      requestDate: '01 Dec 2026',
      reason: 'Order cancelled',
      amount: 999,
      status: 'Rejected'
    }
  ];

  get totalRefunds(): number {
    return this.refunds.length;
  }

  get approvedRefunds(): number {
    return this.refunds.filter(
      refund => refund.status === 'Approved'
    ).length;
  }

  get pendingRefunds(): number {
    return this.refunds.filter(
      refund => refund.status === 'Pending'
    ).length;
  }
}
