using System.ComponentModel.DataAnnotations;

namespace Snack.DTO
{
	public class ResetPasswordDto
	{
		[Required]
		[EmailAddress]
		public string Login { get; set; } = string.Empty;
		[Required]
		public string Token { get; set; } = string.Empty;
		[Required]
		public string NewPassword { get; set; } = string.Empty;
	}
}
