using Snack.DTO.Employe;
using Snack.Models;

namespace Snack.Mapper
{
		public static class EmployeMapper
		{
			public static Employe ToModel(EmployeDTO dto)
			{
				return new Employe
				{
					Login = dto.Login,
                    Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Nom = dto.Nom,
					Prenom = dto.Prenom,
					Genre = dto.Genre,
					Adresse = dto.Adresse,
					Email = dto.Email,
					Telephone = dto.Telephone,
					DateNaissance = dto.DateNaissance,
					Poste = dto.Poste,
					Salaire = dto.Salaire,
					DateEmbauche = dto.DateEmbauche,
					Image = dto.Image
				};
			}

		public static EmployeDTO ToDTO(Employe employe)
		{
			return new EmployeDTO
			{
				IdEmploye = employe.IdEmploye,
				Login = employe.Login,
				Password = employe.Password,
				Nom = employe.Nom,
				Prenom = employe.Prenom,
				Genre = employe.Genre,
				Adresse = employe.Adresse,
				Email = employe.Email,
				Telephone = employe.Telephone,
				DateNaissance = employe.DateNaissance,
				Poste = employe.Poste,
				Salaire = employe.Salaire,
				DateEmbauche = employe.DateEmbauche,
				Image = employe.Image
			};
		}
		public static void UpdateModel(Employe employe, EmployeDTO employeDto)
		{
			employe.Login = employeDto.Login;
			employe.Nom = employeDto.Nom;
			employe.Prenom = employeDto.Prenom;
			employe.Genre = employeDto.Genre;
			employe.Adresse = employeDto.Adresse;
			employe.Email = employeDto.Email;
			employe.Telephone = employeDto.Telephone;
			employe.DateNaissance = employeDto.DateNaissance;
			employe.Poste = employeDto.Poste;
			employe.Salaire = employeDto.Salaire;
			employe.DateEmbauche = employeDto.DateEmbauche;
			employe.Image = employeDto.Image;
		}
	}

}