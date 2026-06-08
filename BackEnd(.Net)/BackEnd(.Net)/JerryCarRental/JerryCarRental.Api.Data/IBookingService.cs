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
    public interface IBookingService
    {
        Task<BookingDto> CreateBookingAsync(int customerId, CreateBookingDto dto);
        Task<IEnumerable<BookingDto>> GetCustomerBookingsAsync(int customerId);
        Task<IEnumerable<BookingDto>> GetAllBookingsAsync(int? cityId = null);
    }

    public class BookingService : IBookingService
    {
        private readonly AppDbContext _db;
        public BookingService(AppDbContext db) { _db = db; }

        public async Task<BookingDto> CreateBookingAsync(int customerId, CreateBookingDto dto)
        {
            if (dto.EndDate <= dto.StartDate) throw new Exception("End date must be after start date.");

            if (dto.StartDate.Date < DateTime.Today)
                throw new Exception("Booking cannot start in the past.");

            var car = await _db.Cars.FirstOrDefaultAsync(c => c.Id == dto.CarId);

            if (car == null)
                throw new Exception("Car not found.");

            if (car.Status != "available")
                throw new Exception("Car is currently unavailable.");

            var isAlreadyBooked = await _db.Bookings.AnyAsync(b =>
    b.CarId == dto.CarId &&
    dto.StartDate < b.EndDate &&
    dto.EndDate > b.StartDate);

            if (isAlreadyBooked)
                throw new Exception("Car is already booked for the selected dates.");

            var days = (dto.EndDate.Date - dto.StartDate.Date).Days;

            var total = car.PricePerDay * days;

            var booking = new Booking
            {
                CarId = car.Id,
                CustomerId = customerId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                TotalPrice = total,
                CityId = car.CityId
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            return new BookingDto
            {
                Id = booking.Id,
                CarId = car.Id,
                CarModel = $"{car.Brand} {car.Model}",
                CustomerId = customerId,
                CustomerName = (await _db.Users.FindAsync(customerId))?.Name ?? "",
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                TotalPrice = booking.TotalPrice,
                CityId = booking.CityId
            };
        }

        public async Task<IEnumerable<BookingDto>> GetCustomerBookingsAsync(int customerId)
        {
            return await _db.Bookings
                .Include(b => b.Car)
                .Include(b => b.Customer)
                .Where(b => b.CustomerId == customerId)
                .Select(b => new BookingDto
                {
                    Id = b.Id,
                    CarId = b.CarId,
                    CarModel = b.Car.Brand + " " + b.Car.Model,
                    CustomerId = b.CustomerId,
                    CustomerName = b.Customer.Name,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    TotalPrice = b.TotalPrice,
                    CityId = b.CityId
                }).ToListAsync();
        }

        public async Task<IEnumerable<BookingDto>> GetAllBookingsAsync(int? cityId = null)
        {
            var q = _db.Bookings.Include(b => b.Car).Include(b => b.Customer).AsQueryable();
            if (cityId.HasValue) q = q.Where(b => b.CityId == cityId.Value);
            return await q.Select(b => new BookingDto
            {
                Id = b.Id,
                CarId = b.CarId,
                CarModel = b.Car.Brand + " " + b.Car.Model,
                CustomerId = b.CustomerId,
                CustomerName = b.Customer.Name,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                TotalPrice = b.TotalPrice,
                CityId = b.CityId
            }).ToListAsync();
        }
    }

}
