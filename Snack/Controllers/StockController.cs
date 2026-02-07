using Microsoft.AspNetCore.Mvc;
using Snack.DTO;
using Snack.Services;

namespace Snack.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class StockController : ControllerBase
	{
		private readonly IStockService _stockService;

		public StockController(IStockService stockService)
		{
			_stockService = stockService;
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_stockService.GetAll());
		}

		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var stock = _stockService.GetById(id);
			return stock != null ? Ok(stock) : NotFound(new { message = "Stock non trouvé" });
		}


		[HttpPost]
		public IActionResult Add([FromBody] StockDTO stockDTO)
		{
			_stockService.Add(stockDTO);
			return Ok(new { message = "Stock ajouté avec succès" });
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, [FromBody] StockDTO stockDTO)
		{
			if (id != stockDTO.IdStock)
				return BadRequest(new { message = "L'ID fourni ne correspond pas à l'objet." });

			var result = await _stockService.UpdateAsync(stockDTO);
			if (!result)
				return NotFound(new { message = "Stock non trouvé." });

			return Ok(new { message = "Stock mis à jour avec succès." });
		}


		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			_stockService.Delete(id);
			return Ok(new { message = "Stock supprimé avec succès" });
		}
	}
}
