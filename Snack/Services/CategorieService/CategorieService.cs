using Microsoft.Extensions.Caching.Distributed;
using Snack.DTO.Categorie;
using Snack.DTO.Produit;
using Snack.Mapper;
using Snack.Models;
using Snack.Repository.CategorieRepository;
using Snack.Repository.ProduitRepository;
using System.Text.Json;

namespace Snack.Services.CategorieService
{
	public class CategorieService : ICategorieService
	{
		private readonly ICategorieRepository _repository;
        private readonly IDistributedCache _cache;

        public CategorieService(ICategorieRepository repository, IDistributedCache cache)
		{
			_repository = repository;
            _cache = cache;
        }
		public void AjouterCategorie(CategorieDTO categorieDTO)
		{
			Categorie categorie = CategorieMapper.ToModel(categorieDTO);
			_repository.Add(categorie);
            _cache.Remove("categories_all");
        }
		public void ModifierCategorie(CategorieDTO categorieDTO)
		{
			Categorie categorie = _repository.GetById(categorieDTO.IdCategorie);
			if (categorie == null) throw new Exception("Categorie introuvable");
			CategorieMapper.UpdateModel(categorie, categorieDTO);
			_repository.Update(categorie);
            _cache.Remove("categories_all");
        }
		public void SupprimerCategorie(int CategorieId)
		{
			Categorie categorie = _repository.GetById(CategorieId);
			if (categorie == null) throw new Exception("Categorie introuvable");
			_repository.Delete(categorie.IdCategorie);
            _cache.Remove("categories_all");
        }
		public CategorieDTO AfficherCategorie(int CategorieId)
		{
			Categorie categorie = _repository.GetById(CategorieId);
			return CategorieMapper.ToDTO(categorie);
		}
        public IEnumerable<CategorieDTO> AfficherToutesLesCategories()
        {
            var cacheKey = "categories_all";
            var cachedData = _cache.GetString(cacheKey);

            if (!string.IsNullOrEmpty(cachedData))
            {
                return JsonSerializer.Deserialize<IEnumerable<CategorieDTO>>(cachedData);
            }

            var categories = _repository.GetAll().Select(CategorieMapper.ToDTO).ToList();

            var json = JsonSerializer.Serialize(categories);
            _cache.SetString(cacheKey, json, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            });

            return categories;
        }


    }
}
