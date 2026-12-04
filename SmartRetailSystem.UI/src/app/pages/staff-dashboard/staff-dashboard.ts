
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';

import {
  InventoryItem,
  InventoryService
} from '../../services/inventory.service';

@Component({
  imports: [CommonModule],
  selector: 'app-staff-dashboard',
  styleUrl: './staff-dashboard.css',
  templateUrl: './staff-dashboard.html',
})
export class StaffDashboard implements OnInit {

  staffName = '';
  staffEmail = '';
  staffRole = 'Staff';

  stockActivities: any[] = [];
  attendance: any[] = [];
  inventory: InventoryItem[] = [];

  private apiUrl = 'http://localhost:5000/api/Inventory';
  private attendanceApiUrl = 'http://localhost:5000/api/Attendance';

  // Temporary Staff ID
  staffId = 1;

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef,
    private inventoryService: InventoryService
  ) { }

  ngOnInit(): void {

    const userData = localStorage.getItem('user');

    if (userData) {
      const user = JSON.parse(userData);

      this.staffName = user.fullName || 'Aarthi M';
      this.staffEmail = user.email || 'staff1@smartretail.com';
      this.staffRole = user.role || 'Staff';

    } else {
      // Temporary demo values
      this.staffName = 'Aarthi M';
      this.staffEmail = 'staff1@smartretail.com';
      this.staffRole = 'Staff';
    }

    this.loadStockActivities();
    this.loadAttendance();
    this.loadInventoryAlerts();
  }

  // Today's date in local timezone
  get todayDate(): string {
    const today = new Date();

    const year = today.getFullYear();
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  // Today's attendance
  get todayAttendance(): any[] {
    return this.attendance.filter(record =>
      record.attendanceDate?.substring(0, 10) === this.todayDate
    );
  }

  // Today's attendance status
  get todayStatus(): string {
    return this.todayAttendance.some(
      record => record.status?.toLowerCase() === 'present'
    ) ? 'Present' : 'Not Marked';
  }

  // Total days present
  get totalPresentDays(): number {
    return new Set(
      this.attendance
        .filter(record =>
          record.status?.toLowerCase() === 'present'
        )
        .map(record => record.attendanceDate?.substring(0, 10))
    ).size;
  }

  // Load stock activities
  loadStockActivities(): void {

    this.http.get<any[]>(`${this.apiUrl}/activity`)
      .subscribe({

        next: (data) => {
          this.stockActivities = data;
          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error('Stock Activity Error:', error);
        }

      });
  }

  // Load ALL attendance records
  loadAttendance(): void {

    this.http.get<any[]>(`${this.attendanceApiUrl}/${this.staffId}`)
      .subscribe({

        next: (data) => {
          this.attendance = data;
          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error('Attendance Error:', error);
        }

      });
  }

  // Load inventory alerts
  loadInventoryAlerts(): void {

    this.inventoryService.getInventory().subscribe({

      next: (data) => {
        this.inventory = data;
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Inventory Alerts Error:', error);
      }

    });
  }

  get lowStockCount(): number {
    return this.inventory.filter(
      item => item.quantity > 0 &&
        item.quantity <= item.reorderLevel
    ).length;
  }

  get outOfStockCount(): number {
    return this.inventory.filter(
      item => item.quantity === 0
    ).length;
  }

  get totalAlerts(): number {
    return this.lowStockCount + this.outOfStockCount;
  }
}
