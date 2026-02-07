using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.Models;

namespace Snack.Repositories
{
    public class CommandeFournisseurRepository : ICommandeFournisseurRepository
    {
        private readonly DbConnexion _context;

        public CommandeFournisseurRepository(DbConnexion context)
        {
            _context = context;
        }

        public async Task<List<CommandeFournisseur>> GetAllAsync()
        {
            return await _context.CommandeFournisseurs.ToListAsync();
        }

        public async Task<CommandeFournisseur> GetByIdAsync(int id)
        {
            return await _context.CommandeFournisseurs.FindAsync(id);
        }

        public async Task AddAsync(CommandeFournisseur commande)
        {
            _context.CommandeFournisseurs.Add(commande);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CommandeFournisseur commande)
        {
            _context.CommandeFournisseurs.Update(commande);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.CommandeFournisseurs.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
