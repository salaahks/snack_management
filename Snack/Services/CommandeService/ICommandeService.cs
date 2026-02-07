using System.Collections.Generic;
using System.Threading.Tasks;
using Snack.DTO;


namespace Snack.Services
{
	public interface ICommandeService
	{
		Task<List<CommandeDTO>> GetAllAsync();
		Task<CommandeDTO> GetByIdAsync(int id);
		Task<CommandeDTO> AddAsync(CommandeDTO dto);
		Task<bool> UpdateAsync(CommandeDTO dto);
		Task<bool> DeleteAsync(int id);
	}

}
