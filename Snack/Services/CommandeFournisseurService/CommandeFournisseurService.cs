using Microsoft.Extensions.Logging;
using Snack.DTO;
using Snack.Helpers;
using Snack.Repositories;

namespace Snack.Services
{
    public class CommandeFournisseurService : ICommandeFournisseurService
    {
        private readonly ICommandeFournisseurRepository _repository;
        private readonly ILogger<CommandeFournisseurService> _logger;

        public CommandeFournisseurService(ICommandeFournisseurRepository repository, ILogger<CommandeFournisseurService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<List<CommandeFournisseurDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(CommandeFournisseurMapper.ToDTO).ToList();
        }

        public async Task<CommandeFournisseurDTO> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity != null ? CommandeFournisseurMapper.ToDTO(entity) : null;
        }

        public async Task<CommandeFournisseurDTO> AddAsync(CommandeFournisseurDTO dto)
        {
            var entity = CommandeFournisseurMapper.ToEntity(dto);
            await _repository.AddAsync(entity);
            _logger.LogInformation($" Commande fournisseur ajoutée : {entity.IdCommandeFournisseur}");
            return CommandeFournisseurMapper.ToDTO(entity);
        }

        public async Task<bool> UpdateAsync(CommandeFournisseurDTO dto)
        {
            var entity = await _repository.GetByIdAsync(dto.IdCommandeFournisseur ?? 0);
            if (entity == null) return false;

            entity.StatutCommande = dto.StatutCommande;
            entity.DateCommande = dto.DateCommande;
            entity.MontantTotal = dto.MontantTotal;
            entity.IdAdmin = dto.IdAdmin;
            entity.IdFournisseur = dto.IdFournisseur;

            await _repository.UpdateAsync(entity);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
