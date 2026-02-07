using Snack.Models;

namespace Snack.Repositories
{
    public interface ICommandeFournisseurRepository
    {
        Task<List<CommandeFournisseur>> GetAllAsync();
        Task<CommandeFournisseur> GetByIdAsync(int id);
        Task AddAsync(CommandeFournisseur commande);
        Task UpdateAsync(CommandeFournisseur commande);
        Task DeleteAsync(int id);
    }
}
