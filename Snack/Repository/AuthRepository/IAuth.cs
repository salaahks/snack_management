using Snack.Models;

namespace Snack.Repository
{
	public interface IAuth
	{
		Admin Create(Admin admin);
        void Update(Admin admin);
        Admin GetByEmail(string login);
		Admin GetById(int adminId);
		Admin getAdminn();
        Employe GetEmployeByLogin(string login);



	}
}
