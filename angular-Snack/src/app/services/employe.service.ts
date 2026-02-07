import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Employe } from '../interfaces/employe';

@Injectable({
  providedIn: 'root'
})
export class EmployeService {
  private apiUrl = 'http://localhost:9000/api/Employe';

  constructor(private http: HttpClient) {}

  getAllEmployes(): Observable<Employe[]> {
    return this.http.get<Employe[]>(this.apiUrl);
  }

  addEmploye(employe: Employe): Observable<any> {
    return this.http.post(this.apiUrl, employe);
  }

  updateEmploye(id: number, employe: Employe): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, employe);
  }

  deleteEmploye(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
