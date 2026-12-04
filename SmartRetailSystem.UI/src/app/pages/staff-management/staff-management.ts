import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { StaffService, Staff } from '../../services/staff.service';

@Component({
  imports: [FormsModule, DatePipe],
  selector: 'app-staff-management',
  styleUrl: './staff-management.css',
  templateUrl: './staff-management.html',
})
export class StaffManagement implements OnInit {

  private staffService = inject(StaffService);

  staffMembers: Staff[] = [];
  searchText = '';
  selectedStatus = '';

  totalStaff = 0;
  activeStaff = 0;
  inactiveStaff = 0;
  onLeaveStaff = 0;

  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadStaff();
  }

  get filteredStaff(): Staff[] {
    return this.staffMembers.filter(staff => {
      const search = this.searchText.toLowerCase();

      const matchesSearch =
        staff.fullName.toLowerCase().includes(search) ||
        staff.email.toLowerCase().includes(search) ||
        staff.employeeCode.toLowerCase().includes(search);

      const matchesStatus =
        !this.selectedStatus ||
        staff.employmentStatus === this.selectedStatus;

      return matchesSearch && matchesStatus;
    });
  }

  loadStaff(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.staffService.getAllStaff().subscribe({
      next: response => {
        this.staffMembers = response.staffMembers;
        this.totalStaff = response.totalStaff;

        this.activeStaff = this.staffMembers.filter(
          s => s.employmentStatus === 'Active'
        ).length;

        this.inactiveStaff = this.staffMembers.filter(
          s => s.employmentStatus === 'Inactive'
        ).length;

        this.onLeaveStaff = this.staffMembers.filter(
          s => s.employmentStatus === 'On Leave'
        ).length;

        this.isLoading = false;
      },
      error: error => {
        console.error('Staff loading error:', error);
        this.isLoading = false;

        this.errorMessage =
          error.status === 401 || error.status === 403
            ? 'Access denied. Please login again as Admin.'
            : 'Unable to load staff details. Please try again.';
      }
    });
  }
}
