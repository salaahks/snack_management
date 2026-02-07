using System.ComponentModel.DataAnnotations;

namespace Snack.DTO
{
	public class ForgetPasswordDTO
	{
		[Required]
		[EmailAddress]
		public string Login { get; set; } = string.Empty;
	}
}
