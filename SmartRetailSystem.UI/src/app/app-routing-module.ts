
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { Checkout } from './checkout/checkout';
import { Home } from './home/home';
import { Products } from './products/products';
import { Cart } from './cart/cart';
import { Orders } from './orders/orders';
import { Payments } from './payments/payments';
import { Refunds } from './refunds/refunds';
import { Profile } from './profile/profile';

const routes: Routes = [
  { path: '', redirectTo: 'Home', pathMatch: 'full' },
  { path: 'Home', component: Home },
  { path: 'products', component: Products },
  { path: 'cart', component: Cart },
  { path: 'checkout', component: Checkout },
  { path: 'orders', component: Orders },
  { path: 'payments', component: Payments },
  { path: 'refunds', component: Refunds },
  { path: 'profile', component: Profile }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }


