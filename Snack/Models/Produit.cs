using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Snack.Models
{
	[Table("Produit")]
	public class Produit
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdProduit { get; set; }
		[Required]
		[Column(TypeName = "nvarchar(50)")]
		public string Libelle { get; set; }

		[Column(TypeName = "nvarchar(max)")]
		public string IngredientRequis { get; set; }

		[Required]
		public double Prix { get; set; }

		[Required]
		public double QuantiteIngredient { get; set; }

		[Column(TypeName = "nvarchar(max)")]
		public string Image { get; set; }
		public bool StatutActived { get; set; }

		[Required]
		public int IdCategorie { get; set; }

		[ForeignKey("IdCategorie")]
		public Categorie Categorie { get; set; }

		[Required]
		public int IdStock { get; set; }
		[ForeignKey("IdStock")]
		public Stock Stock { get; set; }
		public ICollection<CommandeProduit> CommandeProduits { get; set; } = new List<CommandeProduit>();

	}
}
