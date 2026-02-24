using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Support_Ticket_Management_API.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public int? RoleId { get; set; }
    [JsonIgnore]
    public virtual Role? Role { get; set; } = null!;
    [JsonIgnore]

    public virtual ICollection<Ticket> TicketAssignedToNavigations { get; set; } = new List<Ticket>();
    [JsonIgnore]

    public virtual ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();
    [JsonIgnore]

    public virtual ICollection<Ticket> TicketCreatedByNavigations { get; set; } = new List<Ticket>();
    [JsonIgnore]

    public virtual ICollection<TicketStatusLog> TicketStatusLogs { get; set; } = new List<TicketStatusLog>();
}
