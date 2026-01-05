using DeliveryRoutePlanner.API.Data;
using DeliveryRoutePlanner.API.DTOs;
using DeliveryRoutePlanner.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DeliveryRoutePlanner.API.Controllers
{
    [ApiController]
    [Route("api/locations")]
    [Authorize]
    public class LocationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LocationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        //  CREATE 
        // POST: api/locations
        [HttpPost]
        [Authorize]
        public IActionResult Create(LocationDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var exists = _context.Locations.Any(l =>
                l.UserId == userId &&
                Math.Round(l.Latitude, 6) == Math.Round(dto.Latitude, 6) &&
                Math.Round(l.Longitude, 6) == Math.Round(dto.Longitude, 6) &&
                l.Type == dto.Type

            );

            if (exists)
            {
                return BadRequest("Location already exists");
            }

            var location = new Location
            {
                Name = dto.Name,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                UserId = userId,
                Type = dto.Type,

            };

            _context.Locations.Add(location);
            _context.SaveChanges();

            return Ok(location);
        }



        //  READ (ALL) 
        // GET: api/locations
        [HttpGet]
        public IActionResult GetAll()
        {
            int userId = int.Parse(User.FindFirst("id").Value);

            var locations = _context.Locations
                .Where(l => l.UserId == userId)
                .Select(l => new
                {
                    l.Id,
                    l.Name,
                    l.Latitude,
                    l.Longitude,
                    l.Type
                })
                .ToList();

            return Ok(locations);
        }

        //  READ (BY ID) 
        // GET: api/locations/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            int userId = int.Parse(User.FindFirst("id").Value);

            var location = _context.Locations
                .FirstOrDefault(l => l.Id == id && l.UserId == userId);

            if (location == null)
                return NotFound("Location not found");

            return Ok(new
            {
                location.Id,
                location.Name,
                location.Latitude,
                location.Longitude,
                 location.Type
            });
        }

        //  UPDATE 
        // PUT: api/locations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LocationDto dto)
        {
            int userId = int.Parse(User.FindFirst("id").Value);

            var location = _context.Locations
                .FirstOrDefault(l => l.Id == id && l.UserId == userId);

            if (location == null)
                return NotFound("Location not found");

            location.Name = dto.Name;
            location.Latitude = dto.Latitude;
            location.Longitude = dto.Longitude;
            location.Type = dto.Type;

            await _context.SaveChangesAsync();
            return Ok("Location updated successfully");
        }

        // DELETE 
        // DELETE: api/locations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = int.Parse(User.FindFirst("id").Value);

            var location = _context.Locations
                .FirstOrDefault(l => l.Id == id && l.UserId == userId);

            if (location == null)
                return NotFound("Location not found");

            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();

            return Ok("Location deleted successfully");
        }
    }
}
