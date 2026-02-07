using Microsoft.Extensions.Caching.Distributed;
using Snack.DTO.Employe;
using Snack.DTO.Fournisseur;
using Snack.Mapper;
using Snack.Models;
using Snack.Repository.FournisseurRepository;
using System.Text.Json;

namespace Snack.Services.FournisseurService
{
	public class FournisseurService : IFournisseurService
	{
		private readonly IFournisseurRepository _repository;
        private readonly IDistributedCache _cache;

        public FournisseurService(IFournisseurRepository repository, IDistributedCache cache)
		{
			_repository = repository;
            _cache = cache;
        }
		public void AjouterFournisseur(FournisseurDTO fournisseurDTO)
		{
			Fournisseur fournisseur = FournisseurMapper.ToModel(fournisseurDTO);
			_repository.Add(fournisseur);
            _cache.Remove("tous_les_fournisseurs");

        }
        public void ModifierFournisseur(FournisseurDTO fournisseurDTO)
		{
			Fournisseur fournisseur = _repository.GetById(fournisseurDTO.IdFournisseur);
			if (fournisseur == null)
			{
				throw new KeyNotFoundException("Fournisseur introuvable");
			}
			FournisseurMapper.UpdateModel(fournisseur, fournisseurDTO);
			_repository.Update(fournisseur);
            _cache.Remove("tous_les_fournisseurs");

        }
        public void SupprimerFournisseur(int fournisseurID)
		{
			Fournisseur fournisseur = _repository.GetById(fournisseurID);
			if (fournisseur == null)
			{
				throw new KeyNotFoundException("Fournisseur introuvable");
			}
			_repository.Delete(fournisseurID);
            _cache.Remove("tous_les_fournisseurs");

        }
        public FournisseurDTO AfficherFournisseur(int fournisseurID)
		{
			Fournisseur fournisseur = _repository.GetById(fournisseurID);
			if (fournisseur == null)
			{
				throw new KeyNotFoundException("Fournisseur introuvable");
			}
			return FournisseurMapper.ToDTO(fournisseur);
		}
        public IEnumerable<FournisseurDTO> AfficherToutesLesFournisseurs()
        {
            var cacheKey = "tous_les_fournisseurs";
            var cachedData = _cache.GetString(cacheKey);

            if (!string.IsNullOrEmpty(cachedData))
            {
                return JsonSerializer.Deserialize<IEnumerable<FournisseurDTO>>(cachedData);
            }

            var fournisseurs = _repository.GetAll();
            var dtoList = fournisseurs.Select(FournisseurMapper.ToDTO).ToList();

            var json = JsonSerializer.Serialize(dtoList);
            _cache.SetString(cacheKey, json, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
            });

            return dtoList;
        }

    }
}
