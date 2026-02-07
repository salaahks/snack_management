using Snack.Models;
using Snack.Repositories;
using Snack.Repository.EmployeRepository;
using BCrypt.Net;

namespace Snack.Services.Auth
{
	public class EmployeAuthService : IEmployeAuthService
	{
		private readonly IEmployeRepository _repository;

		public EmployeAuthService(IEmployeRepository repository)
		{
			_repository = repository;
		}

		public Employe Authenticate(string login, string password)
		{
			var employe = _repository.GetByLogin(login);

			// Vérifie d'abord si l'employé existe et si son mot de passe est non nul
			if (employe == null || string.IsNullOrWhiteSpace(employe.Password))
				return null;

			try
			{
				// Vérification du mot de passe haché
				if (!BCrypt.Net.BCrypt.Verify(password, employe.Password))
					return null;
			}
			catch (BCrypt.Net.SaltParseException)
			{
				// Mot de passe mal formé ou non haché correctement
				return null;
			}

			return employe;
		}
	}
}