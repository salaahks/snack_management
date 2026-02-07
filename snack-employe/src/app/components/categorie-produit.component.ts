import { Component, OnInit } from '@angular/core';
import { Categorie } from '../interfaces/categorie';
import { Produit } from '../interfaces/produit';
import { ProduitService } from '../services/produit.service';
import { CommonModule } from '@angular/common';
import { PanierComponent } from '../panier/panier.component';
import { CommandeService } from '../services/commande.service';
import { PanierService } from '../services/panier.service';


@Component({
  selector: 'app-categorie-produit',
  standalone: true,
  imports: [CommonModule,PanierComponent],
  templateUrl: './categorie-produit.component.html',
  styleUrl: './categorie-produit.component.css'
})
export class CategorieProduitComponent implements OnInit {
  categories: Categorie[] = [];
  produits: Produit[] = []; 
  selectedCategoryId: number | null = null;
  quantities: { [key: number]: number } = {};
  cart: { produit: Produit, quantite: number }[] = [];
  successMessage: string | null = null;

  constructor(private produitService: ProduitService, private panierService: PanierService) {}

  ngOnInit(): void {
    this.getCategories();
    this.getProduitsActifs();
  }

  getCategories(): void {
    this.produitService.getAllCategories().subscribe({
      next: (data: Categorie[]) => {
        this.categories = data;
      },
    });
  }

  getProduitsActifs(): void {
    // Récupérer uniquement les produits activés
    this.produitService.getProduitsActifs().subscribe({
      next: (data: Produit[]) => {
        this.produits = data;
        console.log("Produits activés :", this.produits);
      },
    });
  }

  getProduitsByCategorie(categorieId: number): void {
    this.selectedCategoryId = categorieId;
    this.produitService.getProduitsByCategorie(categorieId).subscribe({
      next: (data: Produit[]) => {
        console.log("Produits reçus pour la catégorie", categorieId, data);
  
        // Filtrage des produits actifs, en attribuant false par défaut à activedStatus
        this.produits = data.filter(produit => produit.statutActived === true || produit.statutActived === undefined);
        
        console.log("Produits chargés après filtrage :", this.produits);
      },
    });
  }
  
  
  updateQuantity(produitId: number, increase: boolean): void {
    const currentQuantity = this.quantities[produitId] || 1; // Valeur par défaut à 1 si aucune quantité définie
    const newQuantity = increase ? currentQuantity + 1 : currentQuantity - 1;

    // On ne permet pas que la quantité soit inférieure à 1
    if (newQuantity >= 1) {
      this.quantities[produitId] = newQuantity;
    }
  }
  handleAddToCart(produit: Produit) {
    const quantite = this.quantities[produit.idProduit] || 1;
    this.panierService.ajouterProduit(produit, quantite); // 👈 Ajout au panier
  
    this.successMessage = `${produit.libelle} ajouté au panier 🛒`;
  
    setTimeout(() => this.successMessage = null, 3000);
  }
  getStatutText(statut: string): string {
    switch(statut) {
      case 'en_preparation': return 'En préparation';
      case 'livree': return 'Livrée';
      default: return statut;
    }
  }
}
