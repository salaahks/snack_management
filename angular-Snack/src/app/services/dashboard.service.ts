import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CommandeStats } from '../interfaces/commande-stats';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private apiUrl = 'http://localhost:9000/api/Commande/stats';
  constructor(private http: HttpClient) {}

  getStats(): Observable<CommandeStats> {
    return this.http.get<CommandeStats>(this.apiUrl);
  }
}
