using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.Models;
using System;

namespace Snack.Repositories
{
    public class PaiementRepository : IPaiementRepository
    {
        private readonly DbConnexion _context;

        public PaiementRepository(DbConnexion context)
        {
            _context = context;
        }

        public async Task AjouterPaiementAsync(Paiement paiement)
        {
            _context.Paiements.Add(paiement);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Paiement>> GetPaiementsParCommandeAsync(int idCommande)
        {
            return await _context.Paiements
                .Where(p => p.IdCommande == idCommande)
                .ToListAsync();
        }
    }
}