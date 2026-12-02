
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRetailSystem.API.Data;
using SmartRetailSystem.API.DTOs;
using SmartRetailSystem.API.Models;
using SmartRetailSystem.API.Services;

namespace SmartRetailSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class StaffController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;

        public StaffController(
            ApplicationDbContext context,
            AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateStaff(
            [FromBody] CreateStaffRequestDto request)
        {
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == request.Email);

            if (emailExists)
            {
                return Conflict(new
                {
                    message = "Email already exists."
                });
            }

            var staffRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "Staff");

            if (staffRole == null)
            {
                return BadRequest(new
                {
                    message = "Staff role not found."
                });
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                RoleId = staffRole.RoleId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _authService.HashPassword(
                user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Staff account created successfully!",
                userId = user.UserId,
                fullName = user.FullName,
                email = user.Email,
                role = "Staff"
            });
        }
    }
}
