using System.ComponentModel.DataAnnotations;

namespace Snack.DTO.Admin
{
    public class LoginDTO
    {
        public string Login { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
