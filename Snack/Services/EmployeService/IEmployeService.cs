using Snack.DTO.Categorie;
using Snack.DTO.Employe;
using Snack.Models;

namespace Snack.Services.EmployeService
{
	public interface IEmployeService
	{
		void AjouterEmploye(EmployeDTO employeDto);
		void ModifierEmploye(EmployeDTO employeDto);
		void SupprimerEmploye(int employeId);
		EmployeDTO AfficherEmploye(int employeId);
		IEnumerable<EmployeDTO> AfficherToutesLesEmployes();
		LoginEmployeDTO sauth(string login, string password);
	}
}
