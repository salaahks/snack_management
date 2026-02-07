using System.ComponentModel.DataAnnotations;

namespace Snack.DTO.Employe
{
	public class LoginEmployeDTO
	{
		public string Login { get; set; }
		[DataType(DataType.Password)]
		public string Password { get; set; }
	}
}
