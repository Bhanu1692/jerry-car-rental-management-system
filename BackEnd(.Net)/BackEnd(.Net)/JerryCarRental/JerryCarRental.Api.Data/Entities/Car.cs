using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JerryCarRental.Api.Data.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public decimal PricePerDay { get; set; }
        public string Status { get; set; } = "available"; // available / unavailable
        public int CityId { get; set; }
        public City City { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
