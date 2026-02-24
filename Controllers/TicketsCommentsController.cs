using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Support_Ticket_Management_API.DTos;
using Support_Ticket_Management_API.Models;
using System.Security.Claims;

namespace Support_Ticket_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsCommentsController : ControllerBase
    {
        #region configuration
        private readonly IConfiguration _configuration;
        private readonly SupportTicketDbContext _context;

        public TicketsCommentsController(IConfiguration configuration, SupportTicketDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        #endregion

        #region AddComment
        
        [HttpPost("tickets/{id}/comments")]
        public async Task<IActionResult> AddComment(int id, CommentDtos tc)
        {
            int userid = int.Parse(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound("Ticket not found");
            }
            var comment = new TicketComment
            {
                TicketId = id,
                Comment = tc.comment,
                UserId = userid,          
                CreatedAt = DateTime.UtcNow
            };
            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();

            var result = await _context.TicketComments
                .Where(c => c.TicketCommentsId == comment.TicketCommentsId)
                .Select(c => new
                {
                    c.TicketCommentsId,
                    c.Comment,
                    c.CreatedAt,
                    User = new
                    {
                        c.User.UserId,
                        c.User.UserName,
                        Role = new
                        {
                            c.User.Role.RoleId,
                            c.User.Role.Name
                        },
                    }

                }).FirstOrDefaultAsync();

            return Ok(result);
        }
        #endregion

        #region GetCommentsByTicketId
        [HttpGet("tickets/{id}/comments")]
        public async Task<IActionResult> GetCommentsByTicketId(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound("Ticket not found");
            }
            var comments = await _context.TicketComments
                .Where(c => c.TicketId == id)
                .Select(c => new
                {
                    c.TicketCommentsId,
                    c.Comment,
                    c.CreatedAt,
                    User = new
                    {
                        c.User.UserId,
                        c.User.UserName,
                        Role = new
                        {
                            c.User.Role.RoleId,
                            c.User.Role.Name
                        },
                    }
                }).ToListAsync();
            return Ok(comments);
        }
        #endregion

        #region Edit
        [Authorize(Roles = "MANAGER,USER")]
        [HttpPut("comments/{id}")]
        public async Task<IActionResult> EditComment(int id ,CommentDtos cd)
        {
             var comment = await _context.TicketComments
                                .Include(c => c.User)
                                .ThenInclude(u => u.Role)
                                .FirstOrDefaultAsync(c => c.TicketCommentsId == id);

            if(comment == null)
            {
                return NotFound("Comment not found");
            }
            int userid = int.Parse(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
            string role = User.FindFirstValue(ClaimTypes.Role);

            comment.Comment = cd.comment;
            await _context.SaveChangesAsync();

            var result = new
            {
                comment.TicketCommentsId,
                comment.Comment,
                comment.CreatedAt,
                User = new
                {
                    comment.User.UserId,
                    comment.User.UserName,
                    Role = new
                    {
                        comment.User.Role.RoleId,
                        comment.User.Role.Name
                    },
                }
            };
            return Ok(result);
        }
        #endregion

        #region Delete
        [Authorize(Roles = "MANAGER,USER")]
        [HttpDelete("comments/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.TicketComments.FindAsync(id);

            _context.TicketComments.Remove(comment);
            await _context.SaveChangesAsync();
            return Ok("Comment deleted successfully");
        }
        #endregion
    }
}
