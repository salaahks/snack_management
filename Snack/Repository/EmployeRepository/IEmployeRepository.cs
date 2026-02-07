using Snack.Models;

namespace Snack.Repository.EmployeRepository
{
	public interface IEmployeRepository
	{
        Employe GetByLogin(string login);
        Employe GetById(int id);
        void Add(Employe employe);
		void Update(Employe employe);
		void Delete(int id);
		IEnumerable<Employe> GetAll();
		Employe GetByEmail(string login);
		
	}
}
