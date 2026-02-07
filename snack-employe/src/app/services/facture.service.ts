import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Facture } from '../interfaces/facture';


@Injectable({
  providedIn: 'root'
})
export class FactureService {
  private apiUrl = 'https://localhost:9000/api/Facture';

  constructor(private http: HttpClient) {}

  genererFacture(idCommande: number, modePaiement: string): Observable<Facture> {
    return this.http.post<Facture>(`${this.apiUrl}/generer?idCommande=${idCommande}&modePaiement=${modePaiement}`, {});
  }

  getParCommande(idCommande: number): Observable<Facture> {
    return this.http.get<Facture>(`${this.apiUrl}/commande/${idCommande}`);
  }

  exporterFacturePdf(idCommande: number) {
    return this.http.get(`${this.apiUrl}/${idCommande}/export-pdf`, { responseType: 'blob' });
  }
}
