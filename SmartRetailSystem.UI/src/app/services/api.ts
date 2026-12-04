
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  private apiUrl = 'http://localhost:5259/api';

  constructor(private http: HttpClient) {}

  // Get Products
  getProducts(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/Products`);
  }

  // Get Customers
  getCustomers(): Observable<any> {
    return this.http.get(`${this.apiUrl}/Customers`);
  }

  // Get Orders
  getOrders(): Observable<any> {
    return this.http.get(`${this.apiUrl}/Orders`);
  }

  // Create Order
  createOrder(order: {
    customerId: number;
    items: {
      productId: number;
      quantity: number;
    }[];
  }): Observable<any> {
    return this.http.post<any>(
      `${this.apiUrl}/Orders`,
      order
    );
  }

  // Get Payments
  getPayments(): Observable<any> {
    return this.http.get(`${this.apiUrl}/Payments`);
  }

  // Create Payment
  createPayment(payment: {
    orderId: number;
    amount: number;
    paymentMethod: string;
  }): Observable<any> {
    return this.http.post<any>(
      `${this.apiUrl}/Payments`,
      payment
    );
  }

  // Get Refunds
  getRefunds(): Observable<any> {
    return this.http.get(`${this.apiUrl}/Refunds`);
  }
}

