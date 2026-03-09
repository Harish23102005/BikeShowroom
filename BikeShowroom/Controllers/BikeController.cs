using BikeShowroom.Models;
using Microsoft.AspNetCore.Mvc;

namespace BikeShowroom.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BikeController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BikeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("bikes")]
        public IActionResult GetBikes()
        {
            var bikes = _context.Bikes.ToList();
            return Ok(bikes);
        }

        [HttpPost("bikes")]
        public IActionResult AddBike(Bike bike)
        {
            _context.Bikes.Add(bike);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetBikes), new { id = bike.Id }, bike);
        }
        [HttpGet("services")]
        public IActionResult GetServices()
            {
            var services = _context.Services.ToList();
            return Ok(services);
        }
        [HttpPost("services")]
        public IActionResult AddService(Service service)
        {
            _context.Services.Add(service);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetServices), new { id = service.Id }, service);
        }
    }
}
