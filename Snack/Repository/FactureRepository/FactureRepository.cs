using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.Models;

namespace Snack.Repository.FactureRepository
{
    public class FactureRepository : IFactureRepository
    {
        private readonly DbConnexion _context;

        public FactureRepository(DbConnexion context)
        {
            _context = context;
        }

        public async Task<Facture> CreateAsync(Facture facture)
        {
            _context.Factures.Add(facture);
            await _context.SaveChangesAsync();
            return facture;
        }

        public async Task<Facture?> GetByCommandeIdAsync(int idCommande)
        {
            return await _context.Factures.FirstOrDefaultAsync(f => f.IdCommande == idCommande);
        }
    }
}
