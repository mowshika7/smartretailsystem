
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface InventoryItem {
  inventoryId: number;
  productId: number;
  quantity: number;
  reorderLevel: number;
  lastUpdated: string;
}

@Injectable({
  providedIn: 'root'
})
export class InventoryService {

  private apiUrl = 'http://localhost:5000/api/Inventory';

  constructor(private http: HttpClient) { }

  getInventory(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(this.apiUrl);
  }

  updateInventory(productId: number, quantity: number): Observable<InventoryItem> {
    return this.http.put<InventoryItem>(
      `${this.apiUrl}/${productId}`,
      { quantity: quantity }
    );
  }
}
