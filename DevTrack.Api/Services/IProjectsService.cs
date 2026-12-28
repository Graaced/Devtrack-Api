using DevTrack.Api.Models;

namespace DevTrack.Api.Services
{
    /// Project operations used by the controllers.
    /// The methods are already asynchronous: when EF Core replaces the in-memory version,
    /// the signatures stay the same and the controllers do not change.
    public interface IProjectsService
    {
        /// Returns all projects, or only those whose name contains the search text, ignoring case.
        Task<IReadOnlyList<Project>> GetAllAsync(string? search, CancellationToken cancellationToken);

        /// Returns the project with the given id, or null if it does not exist.
        Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken);

        /// Creates a project; throws ConflictException if the code is already in use.
        Task<Project> CreateAsync(Project newProject, CancellationToken cancellationToken);

        /// Replaces the code and name of a project; returns false if it does not exist;
        /// throws ConflictException if another project already uses the code.
        Task<bool> UpdateAsync(int id, Project updatedProject, CancellationToken cancellationToken);

        /// Deletes a project; returns false if it does not exist.
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
