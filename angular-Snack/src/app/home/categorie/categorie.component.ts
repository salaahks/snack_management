  import { Component, OnInit } from '@angular/core';
  import { CommonModule } from '@angular/common';
  import { FormsModule } from '@angular/forms';
  import { Categorie } from '../../interfaces/categorie';
  import { CategorieService } from '../../services/categorie.service';
  import { LayoutComponent } from '../../layout/layout/layout.component';
  import { Router, RouterLink } from '@angular/router';
import { ProduitService } from '../../services/produit.service';
import { Produit } from '../../interfaces/produit';

  @Component({
    selector: 'app-categorie',
    standalone: true,
    imports: [CommonModule, FormsModule, LayoutComponent,RouterLink],
    templateUrl: './categorie.component.html',
    styleUrls: ['./categorie.component.css']
  })
  export class CategorieComponent implements OnInit {
    categories: Categorie[] = [];
    produits: Produit[] = [];
    categorie: Categorie = { idCategorie: 0, libelle: '', image: '' };
    isEditMode = false;
    isFormModalOpen = false;
    showForm = false;
    isDetailsModalOpen = false;
    selectedCategorie: Categorie | null = null;
    imagePreview: string | ArrayBuffer | null = null;

    constructor(private categorieService: CategorieService, private router: Router,  private produitService: ProduitService,) {}

    ngOnInit() {
      this.getAllCategories();
      this.loadCategories();
    }

    getAllCategories() {
      this.categorieService.getAllCategories().subscribe({
        next: (data) => (this.categories = data),
        error: (err) => console.error(err)
      });
    }

    saveCategorie(): void {
      if (this.isEditMode) {
        // Modification
        this.categorieService.updateCategorie(this.categorie.idCategorie, this.categorie).subscribe({
          next: () => {
            this.loadCategories(); // Recharge la liste
            this.closeFormModal();
          },
          error: (error) => console.error('Erreur lors de la modification :', error)
        });
      } else {
        // Ajout
        this.categorieService.addCategorie(this.categorie).subscribe({
          next: () => {
            this.loadCategories();
            this.closeFormModal();
          },
          error: (error) => console.error('Erreur lors de l\'ajout :', error)
        });
      }
    }
    
    
    loadCategories(): void {
      this.categorieService.getAllCategories().subscribe({
        next: (data) => this.categories = data,
        error: (error) => console.error('Erreur lors du chargement des catégories :', error)
      });
    }
    
    editCategorie(cat: Categorie): void {
      this.isEditMode = true;
      this.categorie = { ...cat }; // Copier l'objet pour éviter les effets de bord
      this.imagePreview = cat.image; // Affiche l'image existante
      this.showForm = true; // Ouvre le formulaire
    }    

    deleteCategorie(id: number) {
      this.categorieService.deleteCategorie(id).subscribe({
        next: () => this.getAllCategories(),
        error: (err) => console.error(err)
      });
    }

    toggleForm(): void {
      this.showForm = !this.showForm;
      this.isEditMode = false;
      this.categorie = { idCategorie: 0, libelle: '', image: '' }; 
      this.imagePreview = '';
    }
    
    
    closeFormModal(): void {
      this.showForm = false;
      this.isEditMode = false;
      this.categorie = { idCategorie: 0, libelle: '', image: '' }; 
      this.imagePreview = '';
    }
    

    toggleDetails(cat: Categorie){
      this.selectedCategorie = cat;
      this.isDetailsModalOpen = true;
    }
    openFormModal() {
      this.isEditMode = false;
      this.isFormModalOpen = true;
      this.resetForm();
    }

    showDetailsModal(cat: Categorie) {
      this.selectedCategorie = cat;
      this.isDetailsModalOpen = true;
    }

    closeDetailsModal() {
      this.isDetailsModalOpen = false;
      this.selectedCategorie = null;
    }

    resetForm() {
      this.isEditMode = false;
      this.categorie = { idCategorie: 0, libelle: '', image: '' };
    }

    onFileSelected(event: any): void {
      const file = event.target.files[0];
      if (file) {
        const reader = new FileReader();
        reader.onload = () => {
          this.imagePreview = reader.result as string;
          this.categorie.image = this.imagePreview; // Affecte l'image à la catégorie
        };
        reader.readAsDataURL(file);
      }
    }  
   // categorie.component.ts
   voirProduits(idCategorie: number) {
    this.router.navigate(['/produit', idCategorie]); // Correspond à la route corrigée
  }
}

