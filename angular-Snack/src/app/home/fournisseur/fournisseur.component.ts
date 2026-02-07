import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LayoutComponent } from '../../layout/layout/layout.component';
import { Fournisseur } from '../../interfaces/fournisseur';
import { FournisseurService } from '../../services/fournisseur.service';

@Component({
  selector: 'app-fournisseur',
  standalone: true,
  imports: [CommonModule, FormsModule, LayoutComponent],
  templateUrl: './fournisseur.component.html',
  styleUrls: ['./fournisseur.component.css']
})
export class FournisseurComponent implements OnInit{
  fournisseurs: Fournisseur[] = [];
  fournisseur: Fournisseur = {
    idFournisseur: 0,
    nomFournisseur: '',
    adresse: '',
    email: '',
    telephone: '',
    siteWeb: '',
  };
  isEditMode = false;
  showForm = false; // Formulaire masqué par défaut
  isDetailsModalOpen = false;
  isFormModalOpen = false;
  selectedFournisseur: Fournisseur | null = null; 

  constructor(private fournisseurService: FournisseurService) {}

  ngOnInit() {
    this.getAllFournisseur();
  }

  getAllFournisseur() {
    this.fournisseurService.getAllFournisseur().subscribe({
      next: (data) => this.fournisseurs = data,
    })
  }
    saveFournisseur() {
      if (this.isEditMode) {
        this.fournisseurService.updateFournisseur(this.fournisseur.idFournisseur, this.fournisseur).subscribe({
          next: () => {
            this.getAllFournisseur();
            this.resetForm();
          },
          error: (err) => console.error(err)
        });
      } else {
        this.fournisseurService.addFournisseur(this.fournisseur).subscribe({
          next: () => {
            this.getAllFournisseur();
            this.resetForm();
          },
          error: (err) => console.error(err)
        });
      }
    }
  
    editFournisseur(fourn: Fournisseur) {
      this.isEditMode = true;
      this.fournisseur = { ...fourn };
      this.showForm = true;
    }
  
    deleteFournisseur(id: number) {
      this.fournisseurService.deleteFournisseur(id).subscribe({
        next: () => this.getAllFournisseur(),
        error: (err) => console.error(err)
      });
    }
  
    resetForm() {
      this.isEditMode = false;
      this.showForm = false;
      this.fournisseur = {
        idFournisseur: 0,
        nomFournisseur: '',
        adresse: '',
        email: '',
        telephone: '',
        siteWeb: '',
        };
    }
  
    toggleForm() {
      this.showForm = !this.showForm;
    }
  
    toggleDetails(fourn: Fournisseur) {
      this.selectedFournisseur = fourn;
      this.isDetailsModalOpen = true;
    }
    
    closeFormModal() {
      this.isFormModalOpen = false;
    }
  
    showDetailsModal(fourn: Fournisseur) {
      this.selectedFournisseur = fourn;
      this.isDetailsModalOpen = true;
    }
  
    closeDetailsModal() {
      this.isDetailsModalOpen = false;
      this.selectedFournisseur = null;
    }
  }
  

