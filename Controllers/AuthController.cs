using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Support_Ticket_Management_API.DTos;
using Support_Ticket_Management_API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Support_Ticket_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        #region configuration
        private readonly IConfiguration _configuration;
        private readonly SupportTicketDbContext _context;

        public AuthController(IConfiguration configuration, SupportTicketDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        #endregion

        #region Login
        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginDtos login)
        {
            var existingUser = await _context.Users
                .Include(u => u.Role)
               . FirstOrDefaultAsync(u => u.Email == login.Email && u.Password == login.Password);

            if (existingUser == null)
            {
                return Unauthorized("Invalid email or password");
            }

            var token = GenerateJwtToken(existingUser);

            return Ok(new { Token = token });
        }
        #endregion

        #region GenerateJwtToken
        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.Name)   
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds

            );
            return new JwtSecurityTokenHandler().WriteToken(token); 
        }
        #endregion
    }
}
