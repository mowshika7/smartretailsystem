import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  styleUrl: './profile.css',
  templateUrl: './profile.html',
})
export class Profile {

  isEditing = false;

  customer = {
    name: 'Mowsh',
    email: 'mowsh@gmail.com',
    phone: '9876543210',
    address: 'Salem, Tamil Nadu',
    city: 'Salem',
    pincode: '636001'
  };

  originalCustomer = { ...this.customer };

  editProfile(): void {
    this.originalCustomer = { ...this.customer };
    this.isEditing = true;
  }

  saveProfile(): void {
    this.originalCustomer = { ...this.customer };
    this.isEditing = false;
    alert('Profile updated successfully!');
  }

  cancelEdit(): void {
    this.customer = { ...this.originalCustomer };
    this.isEditing = false;
  }
}
