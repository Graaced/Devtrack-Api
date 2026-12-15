using DevTrack.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        /// Temporary ticket store, shared across all requests.
        private static readonly List<Ticket> tickets =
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

        /// Returns the tickets of a project, optionally filtered by status, or 404 if the project does not exist. GET /api/projects/1/tickets?status=Open
        [HttpGet("/api/projects/{projectId:int}/tickets")]
        public ActionResult<IEnumerable<Ticket>> GetByProject(int projectId, TicketStatus? status)
        {
            // Temporary: reads the projects directly until a shared project service exists
            bool projectExists = ProjectsController.Projects.Any(p => p.Id == projectId);

            if (!projectExists)
            {
                return NotFound();
            }

            IEnumerable<Ticket> result = tickets.Where(t => t.ProjectId == projectId);

            // The status filter is added to the query only when the client sends it
            if (status is not null)
            {
                result = result.Where(t => t.Status == status);
            }

            return Ok(result);
        }
    }
}
