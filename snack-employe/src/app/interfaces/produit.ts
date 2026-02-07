import { Categorie } from './categorie';

export interface Produit {
  idProduit: number;
  libelle: string;
  ingredientRequis: string;
  prix: number;
  quantiteIngredient: number;
  image?: string;
  statutActived: boolean;
  categorie: Categorie;
}
