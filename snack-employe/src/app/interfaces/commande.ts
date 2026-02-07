
export interface CommandeProduit {
  idProduit: number;
  quantite: number;
  libelle: string;
  prix: number;
}

export interface Commande {
  idCommande: number;
  dateCommande: string;
  statutCommande: string;
  montantTotal: number;
  typeCommande: string;
  produits: CommandeProduit[];
}
