import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FactureService } from '../../services/facture.service';
import { Facture } from '../../interfaces/facture';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-facture',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './facture.component.html',
  styleUrls: ['./facture.component.css']
})
export class FactureComponent implements OnInit {
  facture!: Facture;

  constructor(
    private route: ActivatedRoute,
    private factureService: FactureService
  ) {}

  ngOnInit(): void {
    const idCommande = +this.route.snapshot.paramMap.get('idCommande')!;
    this.factureService.getParCommande(idCommande).subscribe({
      next: (data) => {
        this.facture = data;
      },
      error: (err) => {
        console.error('Erreur chargement facture :', err);
      }
    });
  }
telechargerFacturePdf(idCommande: number): void {
    this.factureService.exporterFacturePdf(idCommande).subscribe((response: Blob) => {
      // Créer un lien pour le téléchargement du PDF
      const url = window.URL.createObjectURL(response);
      const a = document.createElement('a');
      a.href = url;
      a.download = `Facture_${idCommande}.pdf`;  // Nom du fichier à télécharger
      a.click();  // Simuler un clic pour démarrer le téléchargement
      window.URL.revokeObjectURL(url);  // Libérer l'URL après usage
    }, error => {
      console.error('Erreur lors du téléchargement du PDF:', error);
    });
  }
  imprimerFacture(): void {
    window.print();
  }
}
