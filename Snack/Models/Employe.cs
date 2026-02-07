using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Snack.Models
{
	[Table("Employe")]
	public class Employe
	{
		[Key] // Clé primaire
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-incrémentation
		public int IdEmploye { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(50)")]
		public string Login { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(100)")]
		public string Password { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(20)")]
		public string Nom { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(20)")]
		public string Prenom { get; set; }

		[Required]
		public bool Genre { get; set; } // true = Homme, false = Femme

		[Required]
		[Column(TypeName = "nvarchar(100)")]
		public string Adresse { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(50)")]
		public string Email { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(15)")]
		public string Telephone { get; set; }

		[Required]
		public DateTime DateNaissance { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(50)")]
		public string Poste { get; set; }

		[Required]
		public double Salaire { get; set; }

		[Required]
		public DateTime DateEmbauche { get; set; }

		[Column(TypeName = "nvarchar(max)")]
		public string Image { get; set; }

	}
}

