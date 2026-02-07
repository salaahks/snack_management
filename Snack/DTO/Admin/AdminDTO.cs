using System.ComponentModel.DataAnnotations;

namespace Snack.DTO.Admin
{
    public class AdminDTO
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Telephone { get; set; }
        public string Login { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas")]
        [DataType(DataType.Password)]

        public string ConfirmPassword { get; set; }
    }
}