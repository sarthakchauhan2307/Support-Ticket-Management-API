namespace Support_Ticket_Management_API.DTos
{
    public class CreateTicketDtos
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Priority { get; set; } = "Medium";
    }
}
