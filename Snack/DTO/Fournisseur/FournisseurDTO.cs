using System.ComponentModel.DataAnnotations.Schema;

namespace Snack.DTO.Fournisseur
{
	public class FournisseurDTO
	{
		public int IdFournisseur { get; set; }
		public string NomFournisseur { get; set; }
		public string Adresse { get; set; }
		public string Email { get; set; }
		public string Telephone { get; set; }
		public string SiteWeb { get; set; }
	}
}
