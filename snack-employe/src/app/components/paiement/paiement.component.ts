import { Component, OnInit } from '@angular/core';
import { PaiementService } from '../../services/paiement.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Paiement } from '../../interfaces/paiement';
import { Commande } from '../../interfaces/commande';
import { CommandeService } from '../../services/commande.service';
import { FactureService } from '../../services/facture.service';

@Component({
  selector: 'app-paiement',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './paiement.component.html',
  styleUrls: ['./paiement.component.css']
})
export class PaiementComponent implements OnInit {
  idCommande!: number;
  commandeDetails!: Commande;
  selectedPaymentMethod: string = '';  
  factureAffichee: boolean = false;
  paiementDetails: any; 

  constructor(
    private route: ActivatedRoute,
    private commandeService: CommandeService,
    private paiementService: PaiementService,
    private factureService: FactureService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const id = params.get('idCommande');
      if (id) {
        this.idCommande = +id;

        this.commandeService.getCommandeById(this.idCommande).subscribe({
          next: (data: Commande) => {
            this.commandeDetails = data;
            console.log('Commande à payer :', this.commandeDetails);
          },
          error: err => {
            console.error('Erreur récupération commande', err);
          }
        });
      }
    });
  }

  confirmPayment(): void {
    if (!this.selectedPaymentMethod) {
      alert('Veuillez sélectionner un mode de paiement');
      return;
    }
  
    const paiement: Paiement = {
      montant: this.commandeDetails.montantTotal,
      modePaiement: this.selectedPaymentMethod,
      datePaiement: new Date().toISOString(),
      idCommande: this.commandeDetails.idCommande
    };
  
    this.paiementService.createPaiement(paiement).subscribe({
      next: (response) => {
        console.log('Paiement effectué avec succès', response);
        this.commandeDetails.statutCommande = 'en_preparation';
  
        this.commandeService.updateCommande(this.commandeDetails).subscribe({
          next: () => {
            console.log('Commande mise à jour avec statut en_preparation');
            this.afficherFacture();
          },
          error: (err) => {
            console.error('Erreur lors de la mise à jour de la commande', err);
            alert('Paiement réussi, mais mise à jour du statut échouée.');
          }
        });
      },
      error: (err) => {
        console.error('Erreur lors du paiement', err);
        alert('Erreur lors du paiement. Veuillez réessayer.');
      }
    });
  }
  
  afficherFacture(): void {
    this.factureAffichee = true;
  }
  
  getNombreTotalArticles(): number {
    return this.commandeDetails?.produits?.reduce((total, produit) => total + produit.quantite, 0) || 0;
  }
  telechargerFacturePdf(): void {
    alert('Facture imprimée avec succès !');
    this.router.navigate(['/layout/commande']);
  }
}
