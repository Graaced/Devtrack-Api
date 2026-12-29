using System.ComponentModel.DataAnnotations;

namespace DevTrack.Api.Options
{
    /// General application settings, read from the "DevTrack" configuration section.
    public class DevTrackOptions
    {
        /// Name of the configuration section.
        public const string SectionName = "DevTrack";

        /// Label of the current environment, shown to the people testing the API.
        [Required]
        public string EnvironmentName { get; set; } = string.Empty;

        /// Maximum number of tickets returned in a single page.
        [Range(1, 200)]
        public int MaxTicketsPerPage { get; set; }
    }
}
