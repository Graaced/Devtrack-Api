namespace DevTrack.Api.Models
{
    public class Project
    {

        /** Unique identifier, assigned by the server. */
        public int Id { get; set; }

        /** Short, unique code used in ticket references (e.g., API-12). */
        public string Code { get; set; } = string.Empty;

        /** Descriptive name of the project. */
        public string Name { get; set; } = string.Empty;
    }
}
