using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRetailSystem.API.Data;
using SmartRetailSystem.API.Models;

namespace SmartRetailSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get attendance by staff ID
        [HttpGet("{staffId}")]
        public async Task<IActionResult> GetAttendance(int staffId)
        {
            var attendance = await _context.Attendances
                .Where(a => a.StaffId == staffId)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

            return Ok(attendance);
        }
    }
}