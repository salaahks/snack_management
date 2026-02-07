using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.DTO;
using Snack.Helpers;
using Snack.Models;
using Snack.Repositories;

namespace Snack.Services.StockService
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _stockRepository;
        private readonly ISmsService _smsService;
        private readonly DbConnexion _context;
        private readonly ILogger<StockService> _logger;

        public StockService(IStockRepository stockRepository, DbConnexion context, ILogger<StockService> logger, ISmsService smsService)
        {
            _stockRepository = stockRepository;
            _context = context;
            _logger = logger;
            _smsService = smsService;
        }

        public List<StockDTO> GetAll() =>
            _stockRepository.GetAll().Select(StockMapper.ToDTO).ToList();

        public StockDTO GetById(int id) =>
            _stockRepository.GetById(id) is Stock stock ? StockMapper.ToDTO(stock) : null;

        public void Add(StockDTO stockDTO)
        {
            var stock = StockMapper.ToEntity(stockDTO);
            stock.DateMiseAJour = DateTime.Now;
            _stockRepository.Add(stock);
        }

		public async Task<bool> UpdateAsync(StockDTO stockDTO)
		{
			var stock = _stockRepository.GetById(stockDTO.IdStock);
			if (stock == null)
				return false;

			stock.QuantiteDisponible = stockDTO.QuantiteDisponible;
			stock.QuantiteReservee = stockDTO.QuantiteReservee;
			stock.PrixUnitaire = stockDTO.PrixUnitaire;
			stock.Image = stockDTO.Image;
			stock.DateMiseAJour = DateTime.Now;

			await _stockRepository.UpdateAsync(stock);
			return true;
		}


		public void Delete(int id)
        {
            var stock = _stockRepository.GetById(id);
            if (stock != null) _stockRepository.Delete(stock);
        }

    }
}
