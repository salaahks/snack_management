using Snack.Data;
using Snack.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Snack.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly DbConnexion _context;

        public StockRepository(DbConnexion context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }


        public List<Stock> GetAll()
        {
             return _context.Stocks.ToList();
        }

        public Stock GetById(int id)
        {
            return _context.Stocks.Find(id);
        }

        public void Add(Stock stock)
        {
            // Vérifier si le produit existe déjà
            if (_context.Stocks.Any(s => s.IdStock == stock.IdStock))
            {
                throw new InvalidOperationException("Ce stock existe déjà dans la base de données.");
            }

            _context.Stocks.Add(stock);
            _context.SaveChanges();
        }


        public async Task UpdateAsync(Stock stock)
        {
            _context.Stocks.Update(stock);
           await _context.SaveChangesAsync();
        }

        public void Delete(Stock stock)
        {
            _context.Stocks.Remove(stock);
            _context.SaveChanges();
        }


        public async Task<IEnumerable<Stock>> GetLowStockItemsAsync(int seuil)
        {
            return await _context.Stocks
                .Where(s => s.QuantiteDisponible <= seuil)
                .ToListAsync();
        }

    }
}
