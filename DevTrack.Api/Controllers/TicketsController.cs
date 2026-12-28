using DevTrack.Api.Models;
using DevTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Controllers
{
    /// Exposes the "tickets" resource. It holds no data and no logic: it turns HTTP requests
    /// into service calls and the results into status codes.
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        /// Used to check that the project exists before reading its tickets.
        private readonly IProjectsService projectsService;

        /// Ticket logic, provided by dependency injection.
        private readonly ITicketsService ticketsService;

        /// The controller knows only the interfaces, not which implementations it receives.
        public TicketsController(IProjectsService projectsService, ITicketsService ticketsService)
        {
            this.projectsService = projectsService;
            this.ticketsService = ticketsService;
        }

        /// Returns the tickets of a project, optionally filtered by status, or 404 if the project does not exist. GET /api/projects/1/tickets?status=Open
        [HttpGet("/api/projects/{projectId:int}/tickets")]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetByProject(int projectId, TicketStatus? status, CancellationToken cancellationToken)
        {
            Project? project = await projectsService.GetByIdAsync(projectId, cancellationToken);

            if (project is null)
            {
                return NotFound();
            }

            IReadOnlyList<Ticket> tickets = await ticketsService.GetByProjectAsync(projectId, status, cancellationToken);
            return Ok(tickets);
        }
    }
}
