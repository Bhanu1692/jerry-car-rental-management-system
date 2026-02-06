using JerryCarRental.Api.Data;
using JerryCarRental.Api.Data.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace JerryCarRental.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _service;
        public BookingsController(IBookingService service) { _service = service; }

        [Authorize]
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateBookingDto dto)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;

            if (claimsIdentity == null)
            {
                throw new Exception("ClaimsIdentity is null. Ensure the user is authenticated.");
            }

           var userId = int.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
           var booking = await _service.CreateBookingAsync(userId, dto);
            return Ok(booking);
        }

        [Authorize]
        [HttpGet("history")]
        public async Task<IActionResult> History()
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;

            if (claimsIdentity == null)
            {
                throw new Exception("ClaimsIdentity is null. Ensure the user is authenticated.");
            }
            var userId = int.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var bookings = await _service.GetCustomerBookingsAsync(userId);
            return Ok(bookings);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? cityId)
        {
            var bookings = await _service.GetAllBookingsAsync(cityId);
            return Ok(bookings);
        }
    }

}
