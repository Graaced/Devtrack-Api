using DevTrack.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        /// Temporary project store, shared across all requests.
        private static readonly List<Project> projects =
        [
            new Project { Id = 1, Code = "API", Name = "Backend API" },
            new Project { Id = 2, Code = "WEB", Name = "Client portal" }
        ];

        /// Read-only access for other controllers, such as the project check in TicketsController.
        internal static IReadOnlyList<Project> Projects => projects;

        /// Returns all projects, or only those whose name contains the search text. GET /api/projects?search=portal
        [HttpGet]
        public ActionResult<IEnumerable<Project>> GetAll(string? search)
        {
           
            if (string.IsNullOrWhiteSpace(search)) 
            {
                return Ok(projects);
            }

            var filteredProjects = projects
                .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
                
            return Ok(filteredProjects);
        }

        /// Returns a project, or 404 if it does not exist. GET /api/projects/1 
        [HttpGet("{id:int}")]
        public ActionResult<Project> GetById(int id)
        {
            Project? project = projects.FirstOrDefault(p => p.Id == id);
            if (project is null)
            {
                return NotFound();
            }
            return Ok(project);
        }

        /// Creates a project and responds 201 with the address of the new resource. POST /api/projects 
        [HttpPost]
        public ActionResult<Project> Create(Project newProject)
        {
            // Unique code as in the database: a duplicate is a conflict with the current state, not a server error
            if (projects.Any(p => p.Code == newProject.Code))
            {
                return Conflict($"Code '{newProject.Code}' is already in use.");
            }

            newProject.Id = projects.Count == 0 ? 1 : projects.Max(p => p.Id) + 1;
            projects.Add(newProject);

            // CreatedAtAction generates the Location header: /api/projects/{id}
            return CreatedAtAction(nameof(GetById), new { id = newProject.Id }, newProject);
        }

        /// Replaces the code and name of a project, or returns 404 if it does not exist. PUT /api/projects/2
        [HttpPut("{id:int}")] 
        public IActionResult Update(int id, Project updatedProject) 
        {
            Project? project = projects.FirstOrDefault(p => p.Id == id);
            if (project is null)
            {
                return NotFound();
            }

            if (projects.Any(p => p.Code == updatedProject.Code && p.Id != id))
            {
                return Conflict($"Code '{updatedProject.Code}' is already in use.");
            }

            project.Code = updatedProject.Code;
            project.Name = updatedProject.Name;

            
            return NoContent();
        }

        /// Deletes a project, or returns 404 if it does not exist. DELETE /api/projects/2
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            Project? project = projects.FirstOrDefault(p => p.Id == id);

            if(project is null) 
            {
                return NotFound();
            }

            projects.Remove(project);

            return NoContent();
        }

    }
}
