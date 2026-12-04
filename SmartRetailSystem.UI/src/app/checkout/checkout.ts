
import { Component } from '@angular/core';
import { ApiService } from '../services/api';

interface CartItem {
  id: number;
  name: string;
  price: number;
  quantity: number;
}

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout {

  selectedPayment: string = 'UPI';
  loading: boolean = false;

  // Testing customer ID: aarthi
  private customerId = 2;

  constructor(private apiService: ApiService) {}

  selectPayment(method: string): void {
    this.selectedPayment = method;
  }

  placeOrder(): void {

    const cart: CartItem[] = JSON.parse(
      localStorage.getItem('smartRetailCart') || '[]'
    );

    if (cart.length === 0) {
      alert('Your cart is empty!');
      return;
    }

    const orderRequest = {
      customerId: this.customerId,
      items: cart.map(item => ({
        productId: item.id,
        quantity: item.quantity
      }))
    };

    this.loading = true;

    // Step 1: Create Order
    this.apiService.createOrder(orderRequest).subscribe({

      next: (order: any) => {

        console.log('Order Created:', order);

        // Step 2: Convert COD to Cash for backend
        const paymentMethod =
          this.selectedPayment === 'COD'
            ? 'Cash'
            : this.selectedPayment;

        const paymentRequest = {
          orderId: order.orderId,
          amount: order.totalAmount,
          paymentMethod: paymentMethod
        };

        // Step 3: Create Payment Record
        this.apiService.createPayment(paymentRequest).subscribe({

          next: (payment: any) => {

            console.log('Payment Created:', payment);

            localStorage.removeItem('smartRetailCart');

            this.loading = false;

            alert(
              'Order placed successfully!\n' +
              'Order ID: ' + order.orderId + '\n' +
              'Total Amount: ₹' + order.totalAmount + '\n' +
              'Payment Method: ' + this.selectedPayment + '\n' +
              'Payment Status: Pending'
            );

            window.location.href = '/products';
          },

          error: (error: any) => {

            console.error('Payment Error:', error);

            this.loading = false;

            alert(
              'Order created, but payment record failed.\n' +
              'Order ID: ' + order.orderId + '\n' +
              'Please contact support before retrying.'
            );
          }

        });
      },

      error: (error: any) => {

        console.error('Order Error:', error);

        this.loading = false;

        const message =
          error.error?.title ||
          error.error ||
          'Unable to place order. Please check stock and customer details.';

        alert('Order Failed: ' + message);
      }

    });
  }
}

