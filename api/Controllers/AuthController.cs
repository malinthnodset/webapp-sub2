using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using api.DTO;
using api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Runtime.Versioning;
using System.Runtime.ExceptionServices;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic;
using api.DAL;

// Endpoints for register and login - validates credentials and generates signed JWT token

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AuthUser> _userManager; // handles pw, hashing, salting and validation
        private readonly SignInManager<AuthUser> _signInManager; // handles sign in flow (session management, 2FA)
        private readonly IConfiguration _configuration; // secure access to app.settings (e.g. JWT secret key)
        private readonly ILogger<AuthController> _logger;
        private readonly IStudentRepository _studentRepository;

        public AuthController(UserManager<AuthUser> userManager, SignInManager<AuthUser> signInManager,
        IConfiguration configuration, ILogger<AuthController> logger, IStudentRepository studentRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _logger = logger;
            _studentRepository = studentRepository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (registerDto.Password != registerDto.ConfirmPassword)
            {
                return BadRequest(new[] { new { Description = "Passwords do not match." } });
            }

            var user = new AuthUser
            {
                Name = registerDto.Name,
                UserName = registerDto.Email,
                Email = registerDto.Email,
                Role = registerDto.Role
            };

            // securely create in DB - w/pw hashing and salting
            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (result.Succeeded)
            {
                // Role assignment
                //await _userManager.AddToRoleAsync(user, registerDto.Role.ToString());

                _logger.LogInformation("[AuthAPIController] user registered for {@Email}", registerDto.Email);
                return Ok(new { Message = "User registered successfully" }); // 200

            }

            _logger.LogWarning("[AuthAPIController] user registration failed for {@Email}", registerDto.Email);
            return BadRequest(result.Errors); // 400
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            // validate pw against stored hash
            if (user != null && await _userManager.CheckPasswordAsync(user, loginDto.Password))
            {
                _logger.LogInformation("[AuthAPIController] user authorised for {@Email}", loginDto.Email);
                
                // Find student-row matching AuthUserId, or create row if none exists 
                var studentId = await _studentRepository.GetOrCreateIdForAuthUserAsync(user);
                // generate token
                var token = GenerateJwtToken(user, studentId);
                return Ok(new AuthSafeResponseDto
                {
                    Token = token,
                    Name = user.Name,
                    Email = user.Email!,
                    Role = user.Role
                }); // 200
            }

            _logger.LogWarning("[AuthAPIController] user not authorised for {@Email}", loginDto.Email);
            return Unauthorized(); // 401
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("[AuthAPIController] user logged out");
            return Ok(new { Message = "logout succesfull" });
        }

        private string GenerateJwtToken(AuthUser user, int studentId)
        {
            var jwtKey = _configuration["Jwt:Key"]; // The secret key used for the signature
            if (string.IsNullOrEmpty(jwtKey)) // Ensure the key is not null or empty
            {
                _logger.LogError("[AuthAPIController] JWT key is missing from configuration.");
                throw new InvalidOperationException("JWT key is missing from configuration.");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)); // Reading the key from the configuration
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256); // Using HMAC SHA256 algorithm for signing the token

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Name, user.Name),      // "name"
                new Claim("role", user.Role.ToString()), // literal key: the frontend reads user.role                
                new Claim(ClaimTypes.NameIdentifier, user.Id), // Unique identifier for the user
                new Claim("studentId", studentId.ToString()), // adds student id to token, so controller doesnt have to look it up in db each time
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Unique identifier for the token
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()) // Issued at timestamp
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(120), // Token expiration time set to 120 minutes
                signingCredentials: credentials); // Signing the token with the specified credentials

            _logger.LogInformation("[AuthAPIController] JWT token created for {@username}", user.UserName);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}