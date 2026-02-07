using Snack.DTO;
using Snack.Models;

namespace Snack.Helpers
{
    public static class CommandeFournisseurMapper
    {
        public static CommandeFournisseur ToEntity(CommandeFournisseurDTO dto)
        {
            return new CommandeFournisseur
            {
                IdCommandeFournisseur = dto.IdCommandeFournisseur ?? 0,
                DateCommande = dto.DateCommande,
                StatutCommande = dto.StatutCommande,
                MontantTotal = dto.MontantTotal,
                IdAdmin = dto.IdAdmin, 
                IdFournisseur = dto.IdFournisseur 
            };
        }


        public static CommandeFournisseurDTO ToDTO(CommandeFournisseur entity)
        {
            return new CommandeFournisseurDTO
            {
                IdCommandeFournisseur = entity.IdCommandeFournisseur,
                DateCommande = entity.DateCommande,
                StatutCommande = entity.StatutCommande,
                MontantTotal = entity.MontantTotal,
                IdAdmin = entity.IdAdmin,
                IdFournisseur = entity.IdFournisseur
            };
        }
    }
}
