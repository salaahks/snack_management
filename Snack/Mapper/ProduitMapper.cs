using Snack.DTO;
using Snack.DTO.Categorie;
using Snack.DTO.Produit;
using Snack.Models;

namespace Snack.Mapper
{
	public static class ProduitMapper
	{
		public static Produit ToModel(ProduitDTO produitDTO)
		{
			return new Produit
			{
				Libelle = produitDTO.Libelle,
				IngredientRequis = produitDTO.IngredientRequis,
				Prix = produitDTO.Prix,
				QuantiteIngredient = produitDTO.QuantiteIngredient,
				Image = produitDTO.Image,
				StatutActived = produitDTO.StatutActived,
				IdCategorie = produitDTO.IdCategorie, 
				IdStock = produitDTO.IdStock
			};
		}

		public static ProduitDTO ToDTO(Produit produit)
		{
			return new ProduitDTO
			{
				IdProduit = produit.IdProduit,
				Libelle = produit.Libelle,
				IngredientRequis = produit.IngredientRequis,
				Prix = produit.Prix,
				QuantiteIngredient = produit.QuantiteIngredient,
				Image = produit.Image,
				StatutActived = produit.StatutActived,
				IdCategorie = produit.Categorie != null ? produit.Categorie.IdCategorie : 0, // Juste l'IdCategorie
				IdStock = produit.Stock != null ? produit.Stock.IdStock : 0
			};
		}


		public static void UpdateModel(Produit produit, ProduitDTO produitDTO)
		{
			produit.Libelle = produitDTO.Libelle;
			produit.IngredientRequis = produitDTO.IngredientRequis;
			produit.Prix = produitDTO.Prix;
			produit.QuantiteIngredient = produitDTO.QuantiteIngredient;
			produit.Image = produitDTO.Image;
			produit.StatutActived = produitDTO.StatutActived;
			produit.IdCategorie = produitDTO.IdCategorie;
			produit.IdStock = produitDTO.IdStock; 
		}
	}
}
