using DevTrack.Api.Models;

namespace DevTrack.Api.Services
{
    /// In-memory implementation of ITicketsService, registered as a Singleton.
    /// The same instance serves parallel requests, so every access to the list goes through a lock.
    public class InMemoryTicketsService : ITicketsService
    {
        /// Stored tickets, shared by all requests. Same initial data as the old static list.
        private readonly List<Ticket> tickets =
        [
            new Ticket
            {
                Id = 1, ProjectId = 1, Title = "Login returns 500 with empty password",
                Type = TicketType.Bug, Priority = Priority.High, Status = TicketStatus.Open,
                EstimatedHours = 3, CreatedAt = new DateTime(2026, 11, 2)
            },
            new Ticket
            {
                Id = 2, ProjectId = 2, Title = "CSV export endpoint",
                Type = TicketType.Feature, Priority = Priority.Medium, Status = TicketStatus.InReview,
                EstimatedHours = 8, CreatedAt = new DateTime(2026, 11, 4)
            },
            new Ticket
            {
                Id = 3, ProjectId = 1, Title = "Order list pagination",
                Type = TicketType.Feature, Priority = Priority.Medium, Status = TicketStatus.Open,
                CreatedAt = new DateTime(2026, 11, 9)
            },
            new Ticket
            {
                Id = 4, ProjectId = 2, Title = "Monthly report query timeout",
                Type = TicketType.Bug, Priority = Priority.Critical, Status = TicketStatus.Closed,
                EstimatedHours = 5, CreatedAt = new DateTime(2026, 11, 10), ClosedAt = new DateTime(2026, 11, 13)
            },
            new Ticket
            {
                Id = 5, ProjectId = 1, Title = "Upgrade project to .NET 11",
                Type = TicketType.Task, Priority = Priority.Low, Status = TicketStatus.InProgress,
                EstimatedHours = 2, CreatedAt = new DateTime(2026, 11, 16)
            },
            new Ticket
            {
                Id = 6, ProjectId = 2, Title = "CSV export integration tests",
                Type = TicketType.Task, Priority = Priority.Low, Status = TicketStatus.Open,
                CreatedAt = new DateTime(2026, 11, 18)
            }
        ];

        /// Prevents two requests from using the list at the same time.
        private readonly Lock ticketsLock = new();

        /// Returns a copy of the project's tickets, optionally filtered by status.
        public Task<IReadOnlyList<Ticket>> GetByProjectAsync(int projectId, TicketStatus? status, CancellationToken cancellationToken)
        {
            lock (ticketsLock)
            {
                IEnumerable<Ticket> result = tickets.Where(t => t.ProjectId == projectId);

                // The status filter is added to the query only when the client sends it
                if (status is not null)
                {
                    result = result.Where(t => t.Status == status);
                }

                // ToList inside the lock: the caller gets a copy, never the live list
                IReadOnlyList<Ticket> copy = result.ToList();
                return Task.FromResult(copy);
            }
        }
    }
}
