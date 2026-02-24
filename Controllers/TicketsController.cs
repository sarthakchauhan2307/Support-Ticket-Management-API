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
    public class TicketsController : ControllerBase
    {
        #region configuration
        private readonly IConfiguration _configuration;
        private readonly SupportTicketDbContext _context;

        public TicketsController(IConfiguration configuration, SupportTicketDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        #endregion

        #region Getalltickets
        [HttpGet]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _context.Tickets.
                Include(p=>p.CreatedByNavigation)
                .Select(t=> new
                {
                    t.TicketId,
                    t.Title,
                    t.Description,
                    t.TicketStatus,
                    t.Priority,
                    t.CreatedAt,
                    CreatedBy = new
                    {
                        t.CreatedByNavigation.UserId,
                        t.CreatedByNavigation.UserName,
                       Role = new
                       {
                           t.CreatedByNavigation.Role.RoleId,
                           t.CreatedByNavigation.Role.Name
                       }
                    }
                }).
                ToListAsync();
            return Ok(tickets);
        }
        #endregion

        #region CreateTicket
        [Authorize(Roles = "USER,MANAGER")]
        [HttpPost]
        public async Task<IActionResult> CreateTicket(CreateTicketDtos tickets)
        {
            int userid = int.Parse(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value );

            var ticket = new Ticket
            {
                Title = tickets.Title,
                Description = tickets.Description,
                Priority = tickets.Priority,
                TicketStatus = "OPEN",
                CreatedBy = userid,
                CreatedAt = DateTime.Now
            };
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return Ok(ticket);
        }
        #endregion

        #region Assighn
        [Authorize(Roles = "MANAGER,SUPPORT")]
        [HttpPut("{id}/assign")]
        public async Task<IActionResult> AssignTicket(int id, AssighnTicketDtos dto)
        {
            int userid = int.Parse(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
            var ticket = await _context.Tickets
                                    .Include(t=>t.CreatedByNavigation)
                                    .ThenInclude(u=>u.Role)
                                    .Include(t=>t.AssignedToNavigation)
                                    .ThenInclude(u=>u.Role)
                                    .FirstOrDefaultAsync(t => t.TicketId == id);

            if (ticket == null)
            {
                return NotFound("Ticket not found");
            }

            var assighnuser = await _context.Users.Include(u => u.Role)
                                .FirstOrDefaultAsync(u => u.UserId == dto.UserId);

            ticket.AssignedTo = dto.UserId;
            await _context.SaveChangesAsync();
            //return Ok(ticket);  

            var result = new
            {
                id = ticket.TicketId,
                title = ticket.Title,
                description = ticket.Description,
                status = ticket.TicketStatus,
                priority = ticket.Priority,
                createdAt = ticket.CreatedAt,

                createdBy = new
                {
                    id = ticket.CreatedByNavigation.UserId,
                    name = ticket.CreatedByNavigation.UserName,
                    email = ticket.CreatedByNavigation.Email,
                    role = new
                    {
                        id = ticket.CreatedByNavigation.Role.RoleId,
                        name = ticket.CreatedByNavigation.Role.Name
                    },
                    createdat = ticket.CreatedByNavigation.CreatedAt
                },

                assighndto = new
                {
                    id = assighnuser.UserId,
                    name = assighnuser.UserName,
                    email = assighnuser.Email,
                    role = new
                    {
                        id = assighnuser.Role.RoleId,
                        name = assighnuser.Role.Name
                    },
                    createdat = ticket.AssignedToNavigation.CreatedAt
                }
            };
            return Ok(result);

        }
        #endregion

        #region StatusChange
        [Authorize(Roles = "MANAGER,SUPPORT")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> ChangeTicketStatus(int id , UpdateStatusDtos up)
        {
            var ticket = await _context.Tickets
                                     .Include(t => t.CreatedByNavigation)
                                     .ThenInclude(u => u.Role)
                                     .Include(t => t.AssignedToNavigation)
                                     .ThenInclude(u => u.Role)
                                     .FirstOrDefaultAsync(t => t.TicketId == id);

            if (ticket == null)
            {
                return NotFound("Ticket not found");
            }

            ticket.TicketStatus = up.TicketStatus.ToUpper();
            await _context.SaveChangesAsync();

            var result = new
            {
                id = ticket.TicketId,
                title = ticket.Title,
                description = ticket.Description,
                status = ticket.TicketStatus,
                priority = ticket.Priority,
                createdAt = ticket.CreatedAt,

                createdBy = new
                {
                    id = ticket.CreatedByNavigation.UserId,
                    name = ticket.CreatedByNavigation.UserName,
                    email = ticket.CreatedByNavigation.Email,
                    role = new
                    {
                        id = ticket.CreatedByNavigation.Role.RoleId,
                        name = ticket.CreatedByNavigation.Role.Name
                    },
                    createdat = ticket.CreatedByNavigation.CreatedAt
                },

                assighndto = new
                {
                    id = ticket.AssignedToNavigation.UserId,
                    name = ticket.AssignedToNavigation.UserName,
                    email = ticket.AssignedToNavigation.Email,
                    role = new
                    {
                        id = ticket.AssignedToNavigation.Role.RoleId,
                        name = ticket.AssignedToNavigation.Role.Name
                    },
                    createdat = ticket.AssignedToNavigation.CreatedAt
                }
            };
            return Ok(result);
        }
        #endregion

        #region Delete
        [Authorize(Roles = "MANAGER")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound("Ticket not found");
            }
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return Ok("Ticket deleted successfully");
        }
        #endregion


    }
}
