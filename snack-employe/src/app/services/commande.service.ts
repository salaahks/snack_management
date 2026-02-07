import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Commande } from '../interfaces/commande';

@Injectable({
  providedIn: 'root'
})
export class CommandeService {
  private apiUrl = 'http://localhost:9000/api/Commande';
  private idCommandeTemporaire: number | null = null;

  constructor(private http: HttpClient) {}

  getAllCommandes(): Observable<Commande[]> {
    return this.http.get<Commande[]>(this.apiUrl);
  }

  // Récupérer une commande par son ID
  getCommandeById(id: number): Observable<Commande> {
    return this.http.get<Commande>(`${this.apiUrl}/${id}`);
  }

  // Ajouter une commande
  addCommande(commande: Commande): Observable<Commande> {
    return this.http.post<Commande>(this.apiUrl, commande);
  }

  // Mettre à jour une commande
  updateCommande(commande: Commande): Observable<boolean> {
    return this.http.put<boolean>(`${this.apiUrl}/${commande.idCommande}`, commande);
  }

  // Supprimer une commande
  deleteCommande(id: number): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/${id}`);
  }
  getIdCommandeTemporaire(): number | null {
    return this.idCommandeTemporaire;
  }
  setIdCommandeTemporaire(id: number): void {
    this.idCommandeTemporaire = id;
  }
}