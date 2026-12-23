using DevTrack.Api.Exceptions;
using DevTrack.Api.Models;
using DevTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Controllers
{
    /// Exposes the "projects" resource. It holds no data and no logic: it turns HTTP requests
    /// into IProjectsService calls and the results into status codes.
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        /// Project logic, provided by dependency injection.
        private readonly IProjectsService projectsService;

        private readonly ILogger<ProjectsController> logger;

        /// The controller knows only the interface, not which implementation it receives.
        public ProjectsController(IProjectsService projectsService, ILogger<ProjectsController> logger)
        {
            this.projectsService = projectsService;
            this.logger = logger;
        }

        /// Returns all projects, or only those whose name contains the search text. GET /api/projects?search=portal
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Project>>> GetAll(string? search, CancellationToken cancellationToken)
        {
            IReadOnlyList<Project> projects = await projectsService.GetAllAsync(search, cancellationToken);
            return Ok(projects);
        }

        /// Returns a project, or 404 if it does not exist. GET /api/projects/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Project>> GetById(int id, CancellationToken cancellationToken)
        {
            Project? project = await projectsService.GetByIdAsync(id, cancellationToken);
            if (project is null)
            {
                logger.LogInformation("Project {ProjectId} not found", id);
                return NotFound();
            }
            return Ok(project);
        }

        /// Creates a project and responds 201 with the address of the new resource, or 409 if the code is in use. POST /api/projects
        [HttpPost]
        public async Task<ActionResult<Project>> Create(Project newProject, CancellationToken cancellationToken)
        {
            try
            {
                Project created = await projectsService.CreateAsync(newProject, cancellationToken);

                // CreatedAtAction generates the Location header: /api/projects/{id}
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ConflictException ex)
            {
                // Temporary: a global error handler will replace this try/catch
                return Conflict(ex.Message);
            }
        }

        /// Replaces the code and name of a project, or returns 404 if it does not exist and 409 if the code is in use. PUT /api/projects/2
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Project updatedProject, CancellationToken cancellationToken)
        {
            try
            {
                bool updated = await projectsService.UpdateAsync(id, updatedProject, cancellationToken);

                if (!updated)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (ConflictException ex)
            {
                // Temporary: same as in Create
                return Conflict(ex.Message);
            }
        }

        /// Deletes a project, or returns 404 if it does not exist. DELETE /api/projects/2
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            bool deleted = await projectsService.DeleteAsync(id, cancellationToken);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
