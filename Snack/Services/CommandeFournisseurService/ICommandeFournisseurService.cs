using Snack.DTO;

namespace Snack.Services
{
    public interface ICommandeFournisseurService
    {
        Task<List<CommandeFournisseurDTO>> GetAllAsync();
        Task<CommandeFournisseurDTO> GetByIdAsync(int id);
        Task<CommandeFournisseurDTO> AddAsync(CommandeFournisseurDTO dto);
        Task<bool> UpdateAsync(CommandeFournisseurDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
