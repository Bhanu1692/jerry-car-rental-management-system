using JerryCarRental.Api.Data;
using JerryCarRental.Api.Data.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JerryCarRental.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _service;
        public CarsController(ICarService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetByCity([FromQuery] int cityId)
            => Ok(await _service.GetCarsByCityAsync(cityId));

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CarDto dto)
            => Ok(await _service.AddCarAsync(dto));

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            await _service.UpdateStatusAsync(id, status);
            return NoContent();
        }
    }
}
