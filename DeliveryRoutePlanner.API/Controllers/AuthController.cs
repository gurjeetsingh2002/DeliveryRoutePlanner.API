using DeliveryRoutePlanner.API.DTOs;
using DeliveryRoutePlanner.API.Models;
using DeliveryRoutePlanner.API.Repositories;
using DeliveryRoutePlanner.API.Repository.IRepository;
using DeliveryRoutePlanner.API.Services;
using DeliveryRoutePlanner.API.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryRoutePlanner.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwtService;

        public AuthController(IUserRepository userRepo, IJwtService jwtService)
        {
            _userRepo = userRepo;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var existing = _userRepo.GetByEmail(dto.Email);
            if (existing != null)
                return BadRequest("User already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _userRepo.Add(user);
            _userRepo.Save();

            return Ok("User registered successfully");
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _userRepo.GetByEmail(dto.Email);
            if (user == null)
                return Unauthorized("Invalid credentials");

            bool isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isValid)
                return Unauthorized("Invalid credentials");

            var token = _jwtService.GenerateToken(user);
            return Ok(new { token });
        }
    }
}
