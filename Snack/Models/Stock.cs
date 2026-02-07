using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Snack.Models
{
	[Table("Stock")]
	public class Stock
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdStock { get; set; }
		[Required]
		public string Libelle { get; set; }
		[Required]
		public double QuantiteDisponible { get; set; }

		[Required]
		public int QuantiteReservee { get; set; }

		[Required]
		public DateTime DateMiseAJour { get; set; }

		[Required]
		public double PrixUnitaire { get; set; }

		[Column(TypeName = "nvarchar(max)")]
		public string Image { get; set; }

	}
}
