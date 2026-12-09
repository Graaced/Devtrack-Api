using DevTrack.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        /** Temporary project store, shared across all requests. */
        private static readonly List<Project> projects =
        [
            new Project { Id = 1, Code = "API", Name = "Backend API" },
            new Project { Id = 2, Code = "WEB", Name = "Client portal" }
        ];

        /** Returns all projects. GET /api/projects */
        [HttpGet]
        public ActionResult<IEnumerable<Project>> GetAll()
        {
            return Ok(projects);
        }

        /** Returns a project, or 404 if it does not exist. GET /api/projects/1 */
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

        /** Creates a project and responds 201 with the address of the new resource. POST /api/projects */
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
    }
}
