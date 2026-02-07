export interface Facture {
    idFacture: number;
    dateFacture: Date;
    datePaiement: Date;
    montantTotal: number;
    modePaiement: string;
    statutPaiement: string;
    idCommande: number;
  }
  