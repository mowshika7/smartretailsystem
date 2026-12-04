
import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { Checkout } from './checkout/checkout';
import { Home } from './home/home';
import { Products } from './products/products';
import { Cart } from './cart/cart';
import { Orders } from './orders/orders';
import { Payments } from './payments/payments';
import { Refunds } from './refunds/refunds';
import { Profile } from './profile/profile';

@NgModule({
  declarations: [
    App,
    Checkout,
    Home,
    Products,
    Cart,
    Orders,
    Payments,
    Refunds,
    Profile
  ],
  imports: [
    BrowserModule,
    CommonModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule
  ],
  providers: [
    provideBrowserGlobalErrorListeners()
  ],
  bootstrap: [App],
})
export class AppModule {}

