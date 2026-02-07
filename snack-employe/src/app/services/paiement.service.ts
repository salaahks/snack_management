import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PaiementService {

  private apiUrl = 'http://localhost:9000/api/Paiement';

  constructor(private http: HttpClient) { }

  createPaiement(paiementData: any): Observable<any> {
    return this.http.post(this.apiUrl, paiementData);
  }

  // Méthode pour récupérer les détails du paiement par ID de commande
  getPaiementDetails(idCommande: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/commande/${idCommande}`);
  }
}
