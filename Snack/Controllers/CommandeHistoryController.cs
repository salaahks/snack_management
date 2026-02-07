using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.Models;

[ApiController]
[Route("api/[controller]")]
public class CommandeHistoryController : ControllerBase
{
    private readonly DbConnexion _context;

    public CommandeHistoryController(DbConnexion context)
    {
        _context = context;
    }

    [HttpGet("{idCommande}")]
    public async Task<IActionResult> GetHistorique(int idCommande)
    {
        var historiques = await _context.CommandeHistories
            .Where(h => h.IdCommande == idCommande)
            .OrderByDescending(h => h.DateAction)
            .ToListAsync();

        return Ok(historiques);
    }
}
