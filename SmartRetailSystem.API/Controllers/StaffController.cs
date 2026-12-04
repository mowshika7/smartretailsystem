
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

        // CREATE STAFF
        [HttpPost("create")]
        public async Task<IActionResult> CreateStaff(
            [FromBody] CreateStaffRequestDto request)
        {
            if (await _context.Users.AnyAsync(
                u => u.Email == request.Email))
            {
                return Conflict(new
                {
                    message = "Email already exists."
                });
            }

            if (await _context.StaffProfiles.AnyAsync(
                s => s.EmployeeCode == request.EmployeeCode))
            {
                return Conflict(new
                {
                    message = "Employee code already exists."
                });
            }

            if (!new[] { "Active", "On Leave", "Inactive" }
                .Contains(request.EmploymentStatus))
            {
                return BadRequest(new
                {
                    message = "Invalid employment status."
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

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var user = new User
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    RoleId = staffRole.RoleId,
                    IsActive = request.EmploymentStatus == "Active",
                    CreatedAt = DateTime.UtcNow
                };

                user.PasswordHash = _authService.HashPassword(
                    user, request.Password);

                _context.Users.Add(user);

                await _context.SaveChangesAsync();

                var profile = new StaffProfile
                {
                    UserId = user.UserId,
                    EmployeeCode = request.EmployeeCode,
                    Phone = request.Phone,
                    Department = request.Department,
                    Designation = request.Designation,
                    Gender = request.Gender,
                    DateOfBirth = request.DateOfBirth,
                    JoiningDate = request.JoiningDate,
                    Address = request.Address,
                    Salary = request.Salary,
                    EmploymentStatus = request.EmploymentStatus,
                    CreatedAt = DateTime.UtcNow
                };

                _context.StaffProfiles.Add(profile);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Staff created successfully!",
                    userId = user.UserId,
                    staffId = profile.StaffId,
                    employeeCode = profile.EmployeeCode,
                    fullName = user.FullName,
                    email = user.Email
                });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    message = "Unable to create staff. Please try again."
                });
            }
        }

        // GET ALL STAFF
        [HttpGet("all")]
        public async Task<IActionResult> GetAllStaff()
        {
            var staffMembers = await (
                from user in _context.Users
                join profile in _context.StaffProfiles
                    on user.UserId equals profile.UserId
                join role in _context.Roles
                    on user.RoleId equals role.RoleId
                where role.RoleName == "Staff"
                orderby user.CreatedAt descending
                select new
                {
                    user.UserId,
                    profile.StaffId,
                    user.FullName,
                    user.Email,
                    profile.EmployeeCode,
                    profile.Phone,
                    profile.Department,
                    profile.Designation,
                    profile.Gender,
                    profile.DateOfBirth,
                    profile.JoiningDate,
                    profile.Address,
                    profile.Salary,
                    profile.EmploymentStatus,
                    user.IsActive,
                    user.CreatedAt
                }
            ).ToListAsync();

            return Ok(new
            {
                totalStaff = staffMembers.Count,
                staffMembers
            });
        }
    }
}
