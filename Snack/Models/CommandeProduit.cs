using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Snack.Models
{
	[Table("CommandeProduit")]
	public class CommandeProduit
	{
		[Required]
		public int IdCommande { get; set; }

		[Required]
		public int IdProduit { get; set; }

		[Required]
		public int Quantite { get; set; }

		[ForeignKey("IdCommande")]
		public Commande Commande { get; set; }

		[ForeignKey("IdProduit")]
		public Produit Produit { get; set; }
	}
}
