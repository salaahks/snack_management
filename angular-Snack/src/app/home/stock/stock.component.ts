import { Component, OnInit } from '@angular/core';
import { Stock } from '../../interfaces/stock';
import { StockService } from '../../services/stock.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SmsService } from '../../services/sms.Service';

@Component({
  selector: 'app-stock',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './stock.component.html',
  styleUrl: './stock.component.css'
})
export class StockComponent implements OnInit {
  stocks: Stock[] = [];
  nouveauStock: Stock = this.initStock();
  modifierMode = false;
  showForm = false;
  alertesStock: string[] = [];

  constructor(private stockService: StockService, private smsService: SmsService) {}

  ngOnInit(): void {
    this.getStocks();
  }

  initStock(): Stock {
    return {
      idStock: 0,
      libelle: '',
      quantiteDisponible: 0,
      quantiteReservee: 0,
      dateMiseAJour: new Date().toISOString(),
      prixUnitaire: 0,
      image: '',
    };
  }

  ajouterStock(): void {
    this.stockService.addStock(this.nouveauStock).subscribe(() => {
      this.getStocks();
      this.fermerFormulaire();
    });
  }

  modifierStock(stock: Stock): void {
    this.modifierMode = true;
    this.nouveauStock = { ...stock };
    this.showForm = true;
  }

  mettreAJourStock(): void {
    console.log('→ Mise à jour stock:', this.nouveauStock);
  
    this.stockService.updateStock(this.nouveauStock.idStock, this.nouveauStock).subscribe(() => {
      console.log('✅ Mise à jour réussie, on recharge la liste');
      this.getStocks();
      this.fermerFormulaire(); // fonction qui reset le form
    });
  }
  
  supprimerStock(id: number): void {
    this.stockService.deleteStock(id).subscribe(() => {
      this.getStocks();
    });
  }

  annulerFormulaire(): void {
    this.fermerFormulaire();
  }

  fermerFormulaire(): void {
    this.nouveauStock = this.initStock();
    this.modifierMode = false;
    this.showForm = false;
  }
  

  verifierAlertes(): void {
    this.alertesStock = this.stocks
      .filter(stock => stock.quantiteDisponible < stock.quantiteReservee)
      .map(stock => `Stock faible pour "${stock.libelle}"`);

    this.stockService.updateAlertes(this.alertesStock);
  }

  getStocks(): void {
    this.stockService.getAllStocks().subscribe(data => {
      console.log('Stocks rechargés:', data); // ← Ajoute ça
      this.stocks = data;
      this.verifierAlertes();
    });
  }
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      const file = input.files[0];
      const reader = new FileReader();
      reader.onload = () => {
        this.nouveauStock.image = reader.result as string;
      };
      reader.readAsDataURL(file);
    }
  }
  notifyStockLow(stockDisponible: number, stockReserve: number) {
    if (stockDisponible < stockReserve) {
      const phoneNumber = '+2126167842';  
      const message = 'Alerte : Stock insuffisant !'; 
      this.sendSms(phoneNumber, message);
    }
  }

  // Envoi du SMS via le service
  sendSms(phoneNumber: string, message: string) {
    this.smsService.sendSms(phoneNumber, message).subscribe({
      next: (response) => {
        console.log('Réponse du backend :', response);
        alert('SMS envoyé avec succès !');
      },
      error: (error) => {
        console.error('Erreur lors de l\'envoi du SMS', error);
        alert('Erreur lors de l\'envoi du SMS.');
      }
    });
  }
  sendLowStockAlert() {
    const phoneNumber = "+212616784273"; // Numéro de téléphone
    const message = "Le stock est bas. Veuillez réapprovisionner.";

    this.smsService.sendSms(phoneNumber, message).subscribe({
      next: (response) => {
        console.log('Réponse du backend:', response);
        alert('SMS envoyé avec succès !');
      },
      error: (error) => {
        console.error('Erreur lors de l\'envoi du SMS:', error);
        alert('Erreur lors de l\'envoi du SMS.');
      }
    });
  }
}
