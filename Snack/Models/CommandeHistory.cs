using System.ComponentModel.DataAnnotations;

namespace Snack.Models
{
	public class CommandeHistory
	{
        [Key]
        public int IdCommandeHistory { get; set; }
		public int IdCommande { get; set; }
		public string Action { get; set; }
		public int IdProduit { get; set; }
		public int? AncienneQuantite { get; set; }
		public int? NouvelleQuantite { get; set; }
		public DateTime DateAction { get; set; } = DateTime.UtcNow;
		public string PerformedBy { get; set; }
	}
}
