using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Snack.Models
{
	[Table("Commande")]
	public class Commande
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdCommande { get; set; }
		[Required]
		public int NumCommande { get; set; }

		[Required]
		public DateTime DateCommande { get; set; }

		[Column(TypeName = "nvarchar(50)")]
		public string StatutCommande { get; set; }

		[Required]
		public double MontantTotal { get; set; }
        
		[Required]
        [Column(TypeName = "nvarchar(20)")]
        [RegularExpression("^(SurPlace|AEmporter)$", ErrorMessage = "Le type de commande doit être 'SurPlace' ou 'AEmporter'.")]
        public string TypeCommande { get; set; }


        public List<CommandeProduit> CommandeProduits { get; set; } = new List<CommandeProduit>();
		public Facture? Facture { get; set; }
		public ICollection<Paiement> Paiements { get; set; }
	}

}
