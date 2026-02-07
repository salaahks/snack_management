import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Produit } from '../interfaces/produit';
import { Categorie } from '../interfaces/categorie';

@Injectable({
  providedIn: 'root'
})
export class ProduitService {
  private apiUrl = 'http://localhost:9000/api/Produit';
  private categorieUrl = 'http://localhost:9000/api/Categorie';

  constructor(private http: HttpClient) {}

  getAllProduits(): Observable<Produit[]> {
    return this.http.get<Produit[]>(this.apiUrl);
  }

  getProduitsByCategorie(categorieId: number): Observable<Produit[]> {
    return this.http.get<Produit[]>(`${this.apiUrl}/by-categorie/${categorieId}`).pipe(
      tap((data) => console.log("Produits reçus pour la catégorie", categorieId, data)) // Log de la réponse de l'API
    );
  }
  

  getAllCategories(): Observable<Categorie[]> {
    return this.http.get<Categorie[]>(this.categorieUrl);
  }
  getProduitsActifs(): Observable<Produit[]> {
    return this.http.get<Produit[]>(`${this.apiUrl}/actifs`);
  }
}