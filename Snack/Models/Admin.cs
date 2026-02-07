using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Snack.Models
{
    [Table("Admin")]
    public class Admin
    {
        [Key] // Clé primaire
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-incrémentation
        public int IdAdmin { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(30)")]
        public string Login { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(255)")]
        [JsonIgnore]
        public string Password { get; set; }
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas")]
        [DataType(DataType.Password)]
        [NotMapped]
        public string ConfirmPassword { get; set; }
        [Required]
        [Column(TypeName = "nvarchar(20)")]
        public string Nom { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(20)")]
        public string Prenom { get; set; }
        [Required]
        [Column(TypeName = "nvarchar(30)")]
        public string Telephone { get; set; }

        ICollection<Employe> Employes { get; set; }
        ICollection<Categorie> Categories { get; set; }
        ICollection<Stock> Stocks { get; set; }
        IList<CommandeFournisseur> CommandeFournisseurs { get; set; }

    }
}
