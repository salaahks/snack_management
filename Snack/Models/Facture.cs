using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Snack.Models
{
	[Table("Facture")]
	public class Facture
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdFacture { get; set; }

		[Required]
		public double MontantTotal { get; set; }

		[Required]
		public DateTime DateFacture { get; set; }

		public DateTime? DatePaiement { get; set; }

		[Column(TypeName = "nvarchar(20)")]
		public string ModePaiement { get; set; }

		[Column(TypeName = "nvarchar(50)")]
		public string StatutPaiement { get; set; }

		[Required]
		public int IdCommande { get; set; }

		[ForeignKey("IdCommande")]
		public Commande Commande { get; set; }
	}

}
