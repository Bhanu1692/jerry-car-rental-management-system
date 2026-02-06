using JerryCarRental.Api.Data.Dtos;
using JerryCarRental.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JerryCarRental.Api.Data
{
    public interface ICityService
    {
        Task<IEnumerable<CityDto>> GetAllCitiesAsync();
        Task<CityDto> GetCityByIdAsync(int id);
        Task<CityDto> AddCityAsync(CityDto dto);
        Task UpdateCityAsync(int id, CityDto dto);
        Task DeleteCityAsync(int id);
    }

    public class CityService : ICityService
    {
        private readonly AppDbContext _db;

        public CityService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<CityDto>> GetAllCitiesAsync()
        {
            return await _db.Cities
                .Select(c => new CityDto { Id = c.Id, Name = c.Name })
                .ToListAsync();
        }

        public async Task<CityDto> GetCityByIdAsync(int id)
        {
            var city = await _db.Cities.FindAsync(id);
            if (city == null) return null;

            return new CityDto { Id = city.Id, Name = city.Name };
        }

        public async Task<CityDto> AddCityAsync(CityDto dto)
        {
            var city = new City { Name = dto.Name };
            _db.Cities.Add(city);
            await _db.SaveChangesAsync();

            dto.Id = city.Id;
            return dto;
        }

        public async Task UpdateCityAsync(int id, CityDto dto)
        {
            var city = await _db.Cities.FindAsync(id);
            if (city == null) throw new Exception("City not found");

            city.Name = dto.Name;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteCityAsync(int id)
        {
            var city = await _db.Cities.FindAsync(id);
            if (city == null) throw new Exception("City not found");

            _db.Cities.Remove(city);
            await _db.SaveChangesAsync();
        }
    }


}
