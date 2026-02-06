using BCrypt.Net;
using JerryCarRental.Api.Data.Entities;

namespace JerryCarRental.Api.Data
{
    public static class DataSeeder
    {
            public static void Seed(AppDbContext db)
            {
                if (!db.Cities.Any())
                {
                    var c1 = new City { Name = "Mumbai" };
                    var c2 = new City { Name = "Delhi" };
                    db.Cities.AddRange(c1, c2);
                    db.SaveChanges();

                    db.Cars.AddRange(
                        new Car { Brand = "Toyota", Model = "Corolla", PricePerDay = 40, Status = "available", CityId = c1.Id },
                        new Car { Brand = "Hyundai", Model = "i20", PricePerDay = 30, Status = "available", CityId = c1.Id },
                        new Car { Brand = "Skoda", Model = "Rapid", PricePerDay = 35, Status = "available", CityId = c2.Id }
                    );
                }

                if (!db.Users.Any())
                {
                    db.Users.AddRange(
                        new User { Name = "Admin", Email = "admin@jerry.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), Role = "Admin" },
                        new User { Name = "Alice", Email = "alice@jerry.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("alice123"), Role = "Customer", CityId = db.Cities.First().Id }
                    );
                }

                db.SaveChanges();
            }
        }
}
