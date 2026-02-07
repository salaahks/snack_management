import { Component, OnInit, DoCheck } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Produit } from '../interfaces/produit';
import { PanierService } from '../services/panier.service';
import { CommandeService } from '../services/commande.service';
import { Commande } from '../interfaces/commande';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PaiementService } from '../services/paiement.service';

@Component({
  selector: 'app-panier',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './panier.component.html',
  styleUrls: ['./panier.component.css']
})
export class PanierComponent implements OnInit, DoCheck {
  cart: { produit: Produit; quantite: number }[] = [];
  montantTotal: number | null = null;
  showPaymentModal: boolean = false;
  selectedPaymentMethod: string = 'card';
  paymentDate: string = new Date().toISOString().split('T')[0]; 
  idCommande: number = 0;
  typeCommande: string = 'sur_place';

  constructor( 
    private panierService: PanierService,
    private commandeService: CommandeService,
    private paiementService: PaiementService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.cart = this.panierService.getCart();
    this.afficherMontantTotal();
  }

  ngDoCheck(): void {
    this.cart = this.panierService.getCart();
    this.afficherMontantTotal();
  }

  modifierQuantite(index: number, augmenter: boolean): void {
    if (augmenter) {
      this.cart[index].quantite++;
    } else if (this.cart[index].quantite > 1) {
      this.cart[index].quantite--;
    }
  }

  supprimerProduit(index: number): void {
    this.cart.splice(index, 1);
  }

  viderPanier(): void {
    this.panierService.clearCart();
    this.cart = [];
    this.montantTotal = null;
  }

  afficherMontantTotal(): void {
    this.montantTotal = this.cart.reduce(
      (total, item) => total + item.produit.prix * item.quantite,
      0
    );
  }

  commander(): void {
    const commande: Commande = {
      idCommande: 0,
      dateCommande: new Date().toISOString(),
      statutCommande: 'en_attente', 
      montantTotal: this.montantTotal ?? 0,
      typeCommande: 'sur_place',
      produits: this.cart.map(p => ({
        idProduit: p.produit.idProduit,
        quantite: p.quantite,
        libelle: p.produit.libelle,
        prix: p.produit.prix
      }))
    };
  
  
    this.commandeService.addCommande(commande).subscribe({
      next: (res: any) => {
        const id = res.idCommande;
        console.log('Commande créée avec succès. ID :', id);
        this.viderPanier();
       
        this.commandeService.getCommandeById(id).subscribe({
          next: (commandeDetails: Commande) => {
            console.log('Détails de la commande :', commandeDetails);
  
            this.router.navigate(['/layout/paiement', id]);
          },
          error: err => {
            console.error('Erreur lors de la récupération des détails de commande', err);
          }
        });
      },
      error: (err) => {
        console.error("Erreur lors de l'enregistrement de la commande", err);
      }
    });
  }
  
  payer(): void {
    if (this.idCommande) {
      this.router.navigate(['/layout/paiement', this.idCommande]);
    } else {
      console.error('Impossible de payer : commande non créée');
    }
  }

  confirmPayment(): void {
    if (this.idCommande !== 0) {
      const paiement = {
        montant: this.montantTotal ?? 0,
        modePaiement: this.selectedPaymentMethod ?? 'inconnu',
        idCommande: this.idCommande
      };
  
      console.log('Paiement confirmé :', paiement);
  
      this.paiementService.createPaiement(paiement).subscribe({
        next: (response) => {
          console.log('Paiement effectué avec succès :', response);
          this.showPaymentModal = false;
  
          // ✅ Mise à jour du statut de la commande
          this.commandeService.getCommandeById(this.idCommande).subscribe({
            next: (commande) => {
              commande.statutCommande = 'en_preparation';
              this.commandeService.updateCommande(commande).subscribe({
                next: () => {
                  console.log('Statut de commande mis à jour à en_preparation');
                  this.viderPanier(); 
                },
                error: (error) => {
                  console.error('Erreur lors de la mise à jour du statut de la commande', error);
                }
              });
            },
            error: (error) => {
              console.error('Erreur lors de la récupération de la commande', error);
            }
          });
        },
        error: (error: any) => {
          console.error('Erreur de paiement :', error);
        }
      });
    } else {
      console.error('ID de commande non valide avant paiement');
    }
  }
  
}
