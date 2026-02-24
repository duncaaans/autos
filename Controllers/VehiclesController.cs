using AutoServiceApi.Data;
using AutoServiceApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VehiclesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public VehiclesController(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Atgriež tikai ielogotā lietotāja (Customer) mašīnas.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userIdStr = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized();

            // Svarīgi: atgriežam tikai plakanus laukus (nav JSON ciklu)
            var vehicles = await _db.Vehicles
                .AsNoTracking()
                .Where(v => v.UserId == userId)
                .Select(v => new
                {
                    v.Id,
                    v.Make,
                    v.Model,
                    v.Year,
                    v.PlateNumber
                })
                .ToListAsync();

            return Ok(vehicles);
        }

        /// <summary>
        /// Pievieno jaunu mašīnu ielogotajam lietotājam (Customer).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VehicleCreateRequest req)
        {
            var userIdStr = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(req.Make) ||
                string.IsNullOrWhiteSpace(req.Model) ||
                string.IsNullOrWhiteSpace(req.PlateNumber))
            {
                return BadRequest("Make, Model un PlateNumber ir obligāti.");
            }

            var v = new Vehicle
            {
                UserId = userId,
                Make = req.Make.Trim(),
                Model = req.Model.Trim(),
                Year = req.Year,
                PlateNumber = req.PlateNumber.Trim()
            };

            _db.Vehicles.Add(v);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = v.Id }, new
            {
                v.Id,
                v.Make,
                v.Model,
                v.Year,
                v.PlateNumber
            });
        }

        public class VehicleCreateRequest
        {
            public string Make { get; set; } = string.Empty;
            public string Model { get; set; } = string.Empty;
            public int Year { get; set; } = 2020;
            public string PlateNumber { get; set; } = string.Empty;
        }
    }
}