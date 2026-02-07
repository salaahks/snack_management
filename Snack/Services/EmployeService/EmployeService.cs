using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Snack.DTO.Categorie;
using Snack.DTO.Employe;
using Snack.Mapper;
using Snack.Models;
using Snack.Repository.EmployeRepository;
using System.Text.Json;

namespace Snack.Services.EmployeService
{
	public class EmployeService : IEmployeService
	{
		private readonly IEmployeRepository _repository;
        private readonly IDistributedCache _cache;

        public EmployeService(IEmployeRepository repository, IDistributedCache cache)
		{
			_repository = repository;
            _cache = cache;
        }
		public void AjouterEmploye(EmployeDTO employeDto)
		{
			Employe employe = EmployeMapper.ToModel(employeDto);
			_repository.Add(employe);
            _cache.Remove("tous_les_employes");

        }
        public void ModifierEmploye(EmployeDTO employeDto)
		{
			Employe employe = _repository.GetById(employeDto.IdEmploye);
			if (employe == null)
			{
				throw new KeyNotFoundException("Employé introuvable");
			}
			EmployeMapper.UpdateModel(employe, employeDto);
			_repository.Update(employe);
            _cache.Remove("tous_les_employes");

        }
        public void SupprimerEmploye(int employeId)
		{
			Employe employe = _repository.GetById(employeId);
			if (employe == null)
			{
				throw new KeyNotFoundException("Employé introuvable");
			}
			_repository.Delete(employeId);
            _cache.Remove("tous_les_employes");

        }

        public EmployeDTO AfficherEmploye(int employeId)
		{
			Employe employe = _repository.GetById(employeId);
			if (employe == null)
			{
				throw new KeyNotFoundException("Employé introuvable");
			}
			return EmployeMapper.ToDTO(employe);
		}
        public IEnumerable<EmployeDTO> AfficherToutesLesEmployes()
        {
            var cacheKey = "tous_les_employes";
            var cachedData = _cache.GetString(cacheKey);

            if (!string.IsNullOrEmpty(cachedData))
            {
                return JsonSerializer.Deserialize<IEnumerable<EmployeDTO>>(cachedData);
            }

            var employes = _repository.GetAll();
            var dtoList = employes.Select(EmployeMapper.ToDTO).ToList();

            var json = JsonSerializer.Serialize(dtoList);
            _cache.SetString(cacheKey, json, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
            });

            return dtoList;
        }

        public LoginEmployeDTO sauth(string login, string password)
		{
			var employe = _repository.GetByEmail(login);

			return new LoginEmployeDTO
			{
				Login = employe.Login,
			};
		}

	}
}