using JerryCarRental.Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JerryCarRental.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitiesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CitiesController(AppDbContext db) { _db = db; }
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Cities.ToListAsync());
    }
}
