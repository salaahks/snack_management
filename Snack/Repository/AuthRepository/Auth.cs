using Snack.Data;
using Snack.Models;

namespace Snack.Repository
{
	public class Auth : IAuth
	{
		private readonly DbConnexion _context;

		public Auth(DbConnexion context)
		{
			_context = context;
		}
		public Admin Create(Admin admin)
		{
			_context.Admins.Add(admin);
			admin.IdAdmin = _context.SaveChanges();
			return admin;
		}
        public void Update(Admin admin)
        {
            _context.Admins.Update(admin);
            _context.SaveChanges();
        }
        public Admin GetByEmail(string login)
		{
			return _context.Admins.FirstOrDefault(e => e.Login == login);
		}
		public Admin GetById(int adminId)
		{
			return _context.Admins.FirstOrDefault(u => u.IdAdmin == adminId);
		}

		public Admin getAdminn()
		{
            return _context.Admins.FirstOrDefault();
        }

        public Employe GetEmployeByLogin(string login)
        {
            return _context.Employes.FirstOrDefault(e => e.Login == login);
        }

    }
}
