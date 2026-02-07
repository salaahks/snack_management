using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Snack.Models
{
	[Table("Paiement")]
	public class Paiement
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdPaiement { get; set; }

		[Required]
		public double Montant { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(30)")]
		public string ModePaiement { get; set; }

		[Required]
		public DateTime DatePaiement { get; set; }

		[Required]
		public int IdCommande { get; set; }

		[ForeignKey("IdCommande")]
		public Commande Commande { get; set; }
	}

}
