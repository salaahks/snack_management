import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Commande } from '../../interfaces/commande';
import { CommandeService } from '../../services/commande.service';
import { ProduitService } from '../../services/produit.service';
import { FormsModule } from '@angular/forms';
import { RouterEvent, RouterLink } from '@angular/router';


@Component({
  selector: 'app-commande',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './commande.component.html',
  styleUrls: ['./commande.component.css']
})
export class CommandeComponent implements OnInit {
  commandes: Commande[] = [];
  produits: any[] = [];
  loading: boolean = true;  
  errorMessage: string = ''; 

  constructor(
    private commandeService: CommandeService,
    private produitService: ProduitService
  ) {}

  ngOnInit(): void {
    this.loadCommandes();
    this.loadProduits();
  }

  loadCommandes(): void {
    this.commandeService.getAllCommandes().subscribe({
      next: (data) => {
        this.commandes = data;
        this.loading = false;  // Chargement terminé
        console.log('Commandes chargées:', data);
      },
      error: (err) => {
        this.errorMessage = 'Erreur lors de la récupération des commandes.';
        this.loading = false;
        console.error(err);
      }
    });
  }

  loadProduits(): void {
    this.produitService.getAllProduits().subscribe({
      next: (data) => {
        this.produits = data;
        console.log('Produits chargés:', data);
      },
      error: (err) => {
        this.errorMessage = 'Erreur lors de la récupération des produits.';
        console.error(err);
      }
    });
  }

  getProduitName(idProduit: number): string {
    const produit = this.produits.find(p => p.idProduit === idProduit);
    return produit ? produit.libelle : 'Produit inconnu';
  }

  calculatePrix(idProduit: number, quantite: number): number {
    const produit = this.produits.find(p => p.idProduit === idProduit);
    return produit ? produit.prix * quantite : 0;
  }

  deleteCommande(id: number): void {
    if (confirm('Voulez-vous vraiment supprimer cette commande ?')) {
      this.commandeService.deleteCommande(id).subscribe({
        next: () => {
          this.loadCommandes(); 
        },
        error: (err) => {
          this.errorMessage = 'Erreur lors de la suppression de la commande.';
          console.error(err);
        }
      });
    }
  }

  updateStatut(commande: Commande): void {
    this.commandeService.updateCommande(commande).subscribe({
      next: () => {
        console.log('Statut de la commande mis à jour');
      },
      error: (err) => {
        this.errorMessage = 'Erreur lors de la mise à jour du statut de la commande.';
        console.error('Erreur lors de la mise à jour', err);
      }
    });
  }

  getBadgeClass(statut: string): string {
    switch (statut) {
      case 'en_preparation':
        return 'badge-preparation';
      case 'livree':
        return 'badge-livree';
      default:
        return 'badge-default';
    }
  }
  getStatusLabel(status: string): string {
    const statusMap: { [key: string]: string } = {
      'en_attente': 'En attente',
      'en_preparation': 'En préparation',
      'livre': 'Livré',
      'livree': 'Livré',
      'paye': 'Payé'
    };
    return statusMap[status] || status;
  }
  
  toggleStatus(commande: any): void {
    if (commande.statutCommande === 'en_preparation') {
      commande.statutCommande = 'livree';  
    } else if (commande.statutCommande === 'livree') {
      commande.statutCommande = 'en_preparation';
    }
    this.commandeService.updateCommande(commande).subscribe({
      next: () => {
        console.log('Statut mis à jour dans la base de données.');
      },
      error: (err) => {
        this.errorMessage = 'Erreur lors de la mise à jour du statut.';
        console.error(err);
      }
    });
  }  

  getStatusClass(status: string): string {
    switch (status) {
      case 'en_attente':
        return 'attente'; 
      case 'en_preparation':
        return 'preparation'; 
      case 'livree':
        return 'livree';  
      default:
        return '';
    }
  }
}
