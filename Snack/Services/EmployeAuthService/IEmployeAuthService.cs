using Snack.Models;

namespace Snack.Services.Auth
{
    public interface IEmployeAuthService
    {
        Employe Authenticate(string login, string password);
    }
}
