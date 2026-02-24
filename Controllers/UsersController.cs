using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Support_Ticket_Management_API.Models;

namespace Support_Ticket_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        #region configuration
        private readonly IConfiguration _configuration;
        private readonly SupportTicketDbContext _context;

        public UsersController(IConfiguration configuration, SupportTicketDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        #endregion

        #region GetAll
        [Authorize(Roles= "MANAGER")]

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users =await _context.Users
                .Include(p=>p.Role)
                .Select(u=> new
                {
                    u.UserId,
                    u.UserName,
                    u.Email,
                    u.CreatedAt,
                    Role = new
                    {
                        u.Role.RoleId,
                        u.Role.Name
                    }
                }).ToListAsync();
            return (Ok(users));

        }
        #endregion

        #region AddUser
        [Authorize(Roles = "MANAGER")]
        [HttpPost]
        public async Task<IActionResult> AddUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
        #endregion
    }
}
