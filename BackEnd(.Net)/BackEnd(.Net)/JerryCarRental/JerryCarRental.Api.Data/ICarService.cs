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
    public interface ICarService
    {
        Task<IEnumerable<CarDto>> GetCarsByCityAsync(int cityId);
        Task<CarDto> AddCarAsync(CarDto dto);
        Task UpdateStatusAsync(int id, string status);
    }


    public class CarService : ICarService
    {
        private readonly AppDbContext _db;
        public CarService(AppDbContext db) { _db = db; }

        public async Task<IEnumerable<CarDto>> GetCarsByCityAsync(int cityId)
        {
            var q = await _db.Cars.Include(c => c.City)
                .Where(c => c.CityId == cityId && c.Status == "available")
                .ToListAsync();

            return q.Select(c => new CarDto
            {
                Id = c.Id,
                Brand = c.Brand,
                Model = c.Model,
                PricePerDay = c.PricePerDay,
                Status = c.Status,
                CityId = c.CityId,
                CityName = c.City.Name
            });
        }

        public async Task<CarDto> AddCarAsync(CarDto dto)
        {
            var car = new Car
            {
                Brand = dto.Brand,
                Model = dto.Model,
                PricePerDay = dto.PricePerDay,
                Status = dto.Status ?? "available",
                CityId = dto.CityId
            };
            _db.Cars.Add(car);
            await _db.SaveChangesAsync();
            dto.Id = car.Id;
            return dto;
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var car = await _db.Cars.FindAsync(id);
            if (car == null) throw new Exception("Car not found");
            car.Status = status;
            await _db.SaveChangesAsync();
        }
    }

}
