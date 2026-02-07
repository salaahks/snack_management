using System.ComponentModel.DataAnnotations.Schema;

namespace Snack.DTO.Categorie
{
	public class CategorieDTO
	{
		public int IdCategorie { get; set; }
		public string Libelle { get; set; }
		public string Image { get; set; }
	}
}
