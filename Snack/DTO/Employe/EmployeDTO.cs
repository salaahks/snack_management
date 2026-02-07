namespace Snack.DTO.Employe
{
	public class EmployeDTO
	{
		public int IdEmploye { get; set; }
		public string Login { get; set; }
		public string Password { get; set; }
		public string Nom { get; set; }
		public string Prenom { get; set; }
		public bool Genre { get; set; }
		public string Adresse { get; set; }
		public string Email { get; set; }
		public string Telephone { get; set; }
		public DateTime DateNaissance { get; set; }
		public string Poste { get; set; }
		public double Salaire { get; set; }
		public DateTime DateEmbauche { get; set; }
		public string Image { get; set; }

	}
}
