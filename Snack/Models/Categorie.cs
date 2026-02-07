using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Snack.Models
{
	[Table("Categorie")]
	public class Categorie
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdCategorie { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(20)")]
		public string Libelle { get; set; }

		[Column(TypeName = "nvarchar(max)")]
		public string Image { get; set; }

		public IList<Produit> Produits { get; set; }
	}
}
