using Snack.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class CommandeFournisseur
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdCommandeFournisseur { get; set; }

    [Required]
    public DateTime DateCommande { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(30)")]
    public string StatutCommande { get; set; }

    [Required]
    public double MontantTotal { get; set; }

    // Clé étrangère pour Admin
    [Required]
    [ForeignKey("Admin")]
    public int IdAdmin { get; set; }
    public Admin Admin { get; set; }

    // Clé étrangère pour Fournisseur
    [Required]
    [ForeignKey("Fournisseur")]
    public int IdFournisseur { get; set; }
    public Fournisseur Fournisseur { get; set; }
}
