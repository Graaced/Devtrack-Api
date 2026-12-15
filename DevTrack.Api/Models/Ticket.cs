namespace DevTrack.Api.Models
{
    public class Ticket
    {
        /// Unique identifier, assigned by the server.
        public int Id { get; set; }

        /// Id of the project the ticket belongs to.
        public int ProjectId { get; set; }

        /// Short description of the work or the problem.
        public string Title { get; set; } = string.Empty;

        public TicketType Type { get; set; }

        public Priority Priority { get; set; }

        public TicketStatus Status { get; set; }

        /// Estimated effort in hours; null when not estimated yet.
        public int? EstimatedHours { get; set; }

        public DateTime CreatedAt { get; set; }

        /// Set when the ticket is closed; null while it is still open.
        public DateTime? ClosedAt { get; set; }
    }
}
