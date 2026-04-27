using Microsoft.AspNetCore.Mvc;
using DailyVisitorAPI.DTOs;
using DailyVisitorAPI.Repositories;
using DailyVisitorAPI.Services;

namespace DailyVisitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserRepository _userRepo;
        private readonly AddressRepository _addressRepo;
        private readonly ServiceProviderRepository _providerRepo;

        public AuthController(
            UserRepository userRepo,
            AddressRepository addressRepo,
            ServiceProviderRepository providerRepo)
        {
            _userRepo = userRepo;
            _addressRepo = addressRepo;
            _providerRepo = providerRepo;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            // =========================
            // 1. CREATE USER
            // =========================
            int userId = await _userRepo.CreateUser(dto);

            // =========================
            // 2. CREATE ADDRESS
            // =========================
            await _addressRepo.Create(
                userId,
                dto.Latitude,
                dto.Longitude,
                dto.Country,
                dto.Province,
                dto.City,
                dto.Area,
                dto.LocationType
            );

            // =========================
            // 3. IF PROVIDER → ADD SERVICE PROVIDER
            // =========================
            if (dto.Role == "Provider")
            {
                await _providerRepo.Create(userId, dto.ServiceRadiusKm ?? 0);
            }

            // =========================
            // RESPONSE
            // =========================
            return Ok(new
            {
                message = "User registered successfully",
                userId = userId,
                role = dto.Role
            });
        }
        [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto, [FromServices] JwtService jwtService)
  {
    
       var user = await _userRepo.Login(dto.UserEmail, dto.UserPassword);

       if (user == null)
          return Unauthorized("Invalid email or password");

        var token = jwtService.GenerateToken(user);

            return Ok(new
            {
                 token = token,
                user = user
          });
    }
    }
}