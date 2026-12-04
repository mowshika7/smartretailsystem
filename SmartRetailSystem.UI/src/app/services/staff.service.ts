
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Staff {
  userId: number;
  staffId: number;
  fullName: string;
  email: string;
  employeeCode: string;
  phone: string;
  department: string;
  designation: string;
  gender: string;
  dateOfBirth: string;
  joiningDate: string;
  address: string;
  salary: number;
  employmentStatus: string;
  isActive: boolean;
  createdAt: string;
}

export interface StaffListResponse {
  totalStaff: number;
  staffMembers: Staff[];
}

@Injectable({
  providedIn: 'root'
})
export class StaffService {

  private apiUrl = 'https://localhost:7195/api/Staff';

  constructor(private http: HttpClient) { }

  private getHeaders(): HttpHeaders {
    const token = localStorage.getItem('token') || '';

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  getAllStaff(): Observable<StaffListResponse> {
    return this.http.get<StaffListResponse>(
      `${this.apiUrl}/all`,
      { headers: this.getHeaders() }
    );
  }
}
