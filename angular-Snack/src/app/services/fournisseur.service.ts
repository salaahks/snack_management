import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Fournisseur } from '../interfaces/fournisseur';

@Injectable({
  providedIn: 'root'
})
export class FournisseurService {
  private apiUrl = 'http://localhost:9000/api/Fournisseur';
  constructor(private http: HttpClient) {}

  getAllFournisseur(): Observable<Fournisseur[]>{
    return this.http.get<Fournisseur[]>(this.apiUrl);
  }
  addFournisseur(fournisseur: Fournisseur) : Observable<any> {
    return this.http.post(this.apiUrl, fournisseur);
  }

  updateFournisseur(id: number, fournisseur: Fournisseur): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, fournisseur);
  }
  deleteFournisseur(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
