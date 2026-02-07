using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Snack.Models
{
	[Table("Fournisseur")]
	public class Fournisseur
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdFournisseur { get; set; }

		[Required]
		[Column(TypeName ="nvarchar(30)")]
		public string? NomFournisseur { get; set; }

		[Required]
		[Column(TypeName ="nvarchar(100)")]
		public string? Adresse { get; set; }

		[Required]
		[Column(TypeName ="nvarchar(60)")]
		public string? Email { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(60)")]
		public string? Telephone { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(60)")]
		public string? SiteWeb { get; set; }
        IList<CommandeFournisseur> CommandeFournisseurs { get; set; }
    }
}