using System.ComponentModel.DataAnnotations;

namespace Snack.DTO
{
	public class AdminDTO
	{
		public string Nom { get; set; }
		public string Prenom { get; set; }
		public string Login { get; set; }
		[DataType(DataType.Password)]
		public string Password { get; set; }
		public string Telephone { get; set; }
	}
}