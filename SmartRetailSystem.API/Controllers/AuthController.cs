
using Microsoft.AspNetCore.Mvc;
using SmartRetailSystem.API.DTOs;
using SmartRetailSystem.API.Services;

namespace SmartRetailSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly TokenService _tokenService;

        public AuthController(
            AuthService authService,
            TokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto request)
        {
            var user = await _authService.AuthenticateAsync(
                request.Email,
                request.Password
            );

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            var token = _tokenService.GenerateToken(user);

            var response = new LoginResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role?.RoleName ?? "Staff",
                Token = token
            };

            return Ok(new
            {
                message = "Login successful!",
                user = response
            });
        }
    }
}
