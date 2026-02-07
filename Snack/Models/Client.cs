using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

[Table("Client")]
public class Client
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public int IdClient { get; set; }

	[Required]
	[Column(TypeName = "nvarchar(20)")]
	public string Nom { get; set; }

	[Required]
	[Column(TypeName = "nvarchar(20)")]
	public string Prenom { get; set; }

	[Required]
	[Column(TypeName = "nvarchar(60)")]
	public string Email { get; set; }

	[Required]
	[Column(TypeName = "nvarchar(15)")]
	public string Telephone { get; set; }

	[Required]
	[Column(TypeName = "nvarchar(100)")]
	public string Adresse { get; set; }

	[Required]
	public DateTime DateNaissance { get; set; }
}

