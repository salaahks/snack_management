using Snack.DTO.Categorie;

namespace Snack.DTO.Produit
{
	public class ProduitDTO
	{
		public int IdProduit { get; set; }
		public string Libelle { get; set; }
		public string IngredientRequis { get; set; }
		public double Prix { get; set; }
		public double QuantiteIngredient { get; set; }
		public string Image { get; set; }
		public bool StatutActived { get; set; }
		public int IdCategorie { get; set; }
		public int IdStock { get; set; }
	}
}
