import { Component, OnInit, ChangeDetectorRef  } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Produit } from '../../interfaces/produit';
import { ProduitService } from '../../services/produit.service';
import { Categorie } from '../../interfaces/categorie';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { LayoutComponent } from '../../layout/layout/layout.component';
import { Stock } from '../../interfaces/stock';
import { StockService } from '../../services/stock.service';


@Component({
  selector: 'app-produit',
  standalone: true,
  imports: [CommonModule, FormsModule, LayoutComponent, RouterModule],
  templateUrl: './produit.component.html',
  styleUrls: ['./produit.component.css']
})
export class ProduitComponent implements OnInit {
  produits: Produit[] = [];
  categories: Categorie[] = [];
  stocks: Stock[] = [];
  categorieId: number = 0;
  produit: Produit = this.initializeProduit();
  isEditMode = false;
  showForm = false;
  imagePreview: string | ArrayBuffer | null = null;
  searchQuery: string = '';
  sortOption: string = '';
  produitsOriginaux: Produit[] = []; 

  constructor(private produitService: ProduitService, private route: ActivatedRoute, private cdr: ChangeDetectorRef, private stockService: StockService) {}

  ngOnInit() {
    this.route.params.subscribe(params => {
      this.categorieId = Number(params['categorieId']);
      console.log(`ID de catégorie récupéré: ${this.categorieId}`);
    
      if (this.categorieId) {
        this.loadProduitsByCategorie(this.categorieId);
      } else {
        this.getProduits();
      }
    });
    

    this.loadCategories();
    this.getStocks();
  }

  initializeProduit(): Produit {
    return {
      idProduit: 0,
      libelle: '',
      ingredientRequis: '',
      prix: 0,
      quantiteIngredient: 0,
      image: '',
      statutActived: true,
      idCategorie: this.categorieId,  
      idStock: 0 
    };
  }

  loadProduits(): void {
    this.produitService.getAllProduits().subscribe({
      next: (data) => {
        this.produits = data;
      },
      error: (err) => console.error('Erreur lors du chargement des produits', err)
    });
  }

  loadCategories(): void {
    this.produitService.getAllCategories().subscribe({
      next: (data) => this.categories = data,
      error: (err) => console.error('Erreur lors du chargement des catégories', err)
    });
  }

  toggleForm(): void {
    this.showForm = !this.showForm;
    this.isEditMode = false;
    this.produit = this.initializeProduit();
    this.imagePreview = null;
  }

  editProduit(produit: Produit): void {
    this.isEditMode = true;
    this.produit = { ...produit };
    this.imagePreview = produit.image;
    this.showForm = true;
  }

  deleteProduit(id: number): void {
    if (confirm("Voulez-vous vraiment supprimer ce produit ?")) {
      this.produitService.deleteProduit(id).subscribe({
        next: () => {
          this.produits = this.produits.filter(p => p.idProduit !== id);
        },
        error: (err) => console.error('Erreur lors de la suppression du produit', err)
      });
    }
  }

  saveProduit(): void {
    console.log(this.produit);  // Affiche les données pour vérifier
    
    // Vérification de l'existence de la catégorie et du stock
    if (!this.produit.libelle || !this.produit.prix || !this.produit.quantiteIngredient || 
        !this.produit.idCategorie || !this.produit.idStock) {
      alert("Veuillez remplir tous les champs obligatoires.");
      return;
    }
    if (this.isEditMode) {
      this.produitService.updateProduit(this.produit.idProduit, this.produit).subscribe({
        next: (updatedProduit) => {
          this.produits = this.produits.map(p => p.idProduit === updatedProduit.idProduit ? updatedProduit : p);
          this.closeFormModal();
          this.cdr.detectChanges();
        },
        error: (err) => console.error('Erreur lors de la mise à jour du produit', err)
      });
    } else {
      this.produitService.addProduit(this.produit).subscribe({
        next: (newProduit) => {
          this.produits.push(newProduit);
          this.closeFormModal();
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error("Erreur lors de l'ajout du produit", err);
          if (err.status === 400) {
            alert("Erreur : " + err.error);  // Affiche le message d'erreur retourné par le serveur
          }
        }
      });
    }
  }

  closeFormModal(): void {
    this.showForm = false;
    this.isEditMode = false;
    this.produit = this.initializeProduit();
    this.imagePreview = null;
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = () => {
        this.imagePreview = reader.result;
        this.produit.image = this.imagePreview as string;  // Vérifie que cette image est correcte
      };
      reader.readAsDataURL(file);
    }
  }

  loadProduitsByCategorie(categorieId: number): void {
    this.produitService.getProduitsByCategorie(categorieId).subscribe({
      next: (data) => {
        this.produits = data;
        this.produitsOriginaux = [...data]; // copie pour recherche/tri
      },
      error: (err) => console.error('Erreur lors du chargement des produits par catégorie', err)
    });
  }
  

  changerStatut(produit: Produit): void {
    console.log('Produit ID:', produit.idProduit);
  
    if (!produit.idProduit) {
      console.error('ID du produit non défini');
      return;
    }
  
    const statutActif = !produit.statutActived;
  
    this.produitService.updateActivedStatus(produit.idProduit, statutActif).subscribe({
      next: () => {
        produit.statutActived = statutActif;
        console.log('Statut du produit mis à jour');
      },
      error: (err) => {
        console.error('Erreur lors du changement de statut:', err);
        if (err.status === 404) {
          alert('Produit introuvable');
        } else {
          alert('Erreur lors de la mise à jour du statut');
        }
      }
    });
  }

  getStocks(): void {
    this.stockService.getAllStocks().subscribe((data) => {
      this.stocks = data;
    });
  }
  getProduits(): void {
    this.produitService.getAllProduits().subscribe((data) => {
      this.produits = data;
      this.produitsOriginaux = [...data]; // copie originale
    });
  }
  
  onSearch(): void {
    const query = this.searchQuery.toLowerCase().trim();
    if (!query) {
      this.produits = [...this.produitsOriginaux]; // si vide, afficher tout
    } else {
      this.produits = this.produitsOriginaux.filter(p =>
        p.libelle.toLowerCase().includes(query)
      );
    }
    this.onSort(); // appliquer le tri
  }
  
  
  onSort(): void {
    switch (this.sortOption) {
      case 'libelle':
        this.produits.sort((a, b) => a.libelle.localeCompare(b.libelle));
        break;
      case 'prix':
        this.produits.sort((a, b) => a.prix - b.prix);
        break;
      case 'quantite':
        this.produits.sort((a, b) => a.quantiteIngredient - b.quantiteIngredient);
        break;
      default:
        break;
    }
  }
}