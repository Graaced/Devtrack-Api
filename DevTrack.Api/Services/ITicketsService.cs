using DevTrack.Api.Models;

namespace DevTrack.Api.Services
{
    /// Ticket operations used by the controllers.
    /// Asynchronous like IProjectsService, so a database implementation can replace the in-memory one.
    public interface ITicketsService
    {
        /// Returns the tickets of a project, filtered by status when one is given.
        /// Does not check that the project exists: an unknown project gives an empty list.
        Task<IReadOnlyList<Ticket>> GetByProjectAsync(int projectId, TicketStatus? status, CancellationToken cancellationToken);
    }
}
