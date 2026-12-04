using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRetailSystem.API.Data;

namespace SmartRetailSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TestController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("db")]
        public async Task<IActionResult> CheckDatabase()
        {
            
            bool connected = await _context.Database.CanConnectAsync();

            if (connected)
                return Ok("Database Connected Successfully!");

            return StatusCode(500, "Database Connection Failed!");
        }
    }
}