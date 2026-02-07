import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { Stock } from '../interfaces/stock';

@Injectable({
  providedIn: 'root'
})
export class StockService {
  private apiUrl = 'http://localhost:9000/api/Stock';
  private alertesSubject = new BehaviorSubject<string[]>([]);
  alertes$ = this.alertesSubject.asObservable();

  constructor(private http: HttpClient) { }

  getAllStocks(): Observable<Stock[]> {
    return this.http.get<Stock[]>(this.apiUrl);
  }

  getStockById(id: number): Observable<Stock> {
    return this.http.get<Stock>(`${this.apiUrl}/${id}`);
  }

  addStock(stock: Stock): Observable<any> {
    return this.http.post(this.apiUrl, stock);
  }

  updateStock(id: number, stock: Stock): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, stock);
  }

  deleteStock(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
  updateAlertes(alertes: string[]) {
    this.alertesSubject.next(alertes);
  }
}
