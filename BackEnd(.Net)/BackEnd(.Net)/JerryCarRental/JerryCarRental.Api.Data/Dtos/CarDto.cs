using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JerryCarRental.Api.Data.Dtos
{
    public class CarDto
    {
        public int Id { get; set; }
        public string Model { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public decimal PricePerDay { get; set; }
        public string Status { get; set; } = null!;
        public int CityId { get; set; }
        [NotMapped]
        public string? CityName { get; set; }
    }

}
