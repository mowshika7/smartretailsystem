
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRetailSystem.API.Data;

namespace SmartRetailSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseTestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DatabaseTestController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                bool connected = await _context.Database.CanConnectAsync();

                if (connected)
                {
                    return Ok(new
                    {
                        message = "Database connected successfully!",
                        database = "Smartretail",
                        status = "Connected"
                    });
                }

                return StatusCode(500, new
                {
                    message = "Database connection failed",
                    status = "Disconnected"
                });
            }
            catch
            {
                return StatusCode(500, new
                {
                    message = "Unable to connect to database. Check connection settings.",
                    status = "Error"
                });
            }
        }
    }
}
