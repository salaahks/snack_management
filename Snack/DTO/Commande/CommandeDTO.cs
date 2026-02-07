using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Snack.DTO
{
	public class CommandeDTO
	{
		public int? IdCommande { get; set; }
		public int NumCommande { get; set; }

		[Required]
		public DateTime DateCommande { get; set; } = DateTime.UtcNow;

		[Required]
		[StringLength(50)]
		public string StatutCommande { get; set; }

		[Required]
		public double MontantTotal { get; set; }
        [Required]
        public string TypeCommande { get; set; }

        public List<CommandeProduitDTO> Produits { get; set; } = new List<CommandeProduitDTO>();
	}

	public class CommandeProduitDTO
	{
		public int IdProduit { get; set; }
		public string Libelle { get; set; }
		public double Prix { get; set; } 
		public int Quantite { get; set; }
	}
}
		