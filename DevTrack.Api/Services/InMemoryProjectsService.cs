using DevTrack.Api.Exceptions;
using DevTrack.Api.Models;

namespace DevTrack.Api.Services
{
    /// In-memory implementation of IProjectsService, registered as a Singleton.
    /// The same instance serves parallel requests, so every access to the list goes through a lock.
    public class InMemoryProjectsService : IProjectsService
    {
        /// Stored projects, shared by all requests. Same initial data as the old static list.
        private readonly List<Project> projects =
        [
            new Project { Id = 1, Code = "API", Name = "Backend API" },
            new Project { Id = 2, Code = "WEB", Name = "Client portal" }
        ];

        /// Prevents two requests from using the list at the same time.
        private readonly Lock projectsLock = new();

        /// Returns a copy of the list, optionally filtered by name.
        public Task<IReadOnlyList<Project>> GetAllAsync(string? search, CancellationToken cancellationToken)
        {
            lock (projectsLock)
            {
                IEnumerable<Project> result = projects;

                if (!string.IsNullOrWhiteSpace(search))
                {
                    result = result.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
                }

                // ToList inside the lock: the caller gets a copy, never the live list
                IReadOnlyList<Project> copy = result.ToList();
                return Task.FromResult(copy);
            }
        }

        /// Finds a project by id.
        public Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            lock (projectsLock)
            {
                Project? project = projects.FirstOrDefault(p => p.Id == id);
                return Task.FromResult(project);
            }
        }

        /// Assigns the id and stores the project if its code is free.
        public Task<Project> CreateAsync(Project newProject, CancellationToken cancellationToken)
        {
            lock (projectsLock)
            {
                // Check and insert under the same lock: otherwise two parallel requests
                // with the same code could both pass the check
                if (projects.Any(p => p.Code == newProject.Code))
                {
                    throw new ConflictException($"Code '{newProject.Code}' is already in use.");
                }

                // Same rule as before the refactoring (highest id + 1), so the API behaviour does not change
                newProject.Id = projects.Count == 0 ? 1 : projects.Max(p => p.Id) + 1;
                projects.Add(newProject);
                return Task.FromResult(newProject);
            }
        }

        /// Replaces code and name if the project exists and no other project uses the new code.
        public Task<bool> UpdateAsync(int id, Project updatedProject, CancellationToken cancellationToken)
        {
            lock (projectsLock)
            {
                Project? project = projects.FirstOrDefault(p => p.Id == id);
                if (project is null)
                {
                    return Task.FromResult(false);
                }

                if (projects.Any(p => p.Code == updatedProject.Code && p.Id != id))
                {
                    throw new ConflictException($"Code '{updatedProject.Code}' is already in use.");
                }

                project.Code = updatedProject.Code;
                project.Name = updatedProject.Name;

                return Task.FromResult(true);
            }
        }

        /// Removes the project if it exists.
        public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            lock (projectsLock)
            {
                Project? project = projects.FirstOrDefault(p => p.Id == id);

                if (project is null)
                {
                    return Task.FromResult(false);
                }

                projects.Remove(project);

                return Task.FromResult(true);
            }
        }
    }
}
