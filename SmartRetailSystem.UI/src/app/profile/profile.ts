
import { Component } from '@angular/core';

@Component({
  selector: 'app-profile',
  standalone: false,
  styleUrl: './profile.css',
  templateUrl: './profile.html',
})
export class Profile {

  isEditing = false;

  customer = {
    name: 'John Doe',
    email: 'john.doe@gmail.com',
    phone: '9876543210',
    address: 'Salem, Tamil Nadu',
    city: 'Salem',
    pincode: '636001'
  };

  originalCustomer = { ...this.customer };

  // Enable Edit Mode
  editProfile(): void {
    this.originalCustomer = { ...this.customer };
    this.isEditing = true;
  }

  // Save Profile Changes
  saveProfile(): void {
    this.originalCustomer = { ...this.customer };
    this.isEditing = false;

    alert('Profile updated successfully!');
  }

  // Cancel Editing and Restore Original Details
  cancelEdit(): void {
    this.customer = { ...this.originalCustomer };
    this.isEditing = false;
  }

}

