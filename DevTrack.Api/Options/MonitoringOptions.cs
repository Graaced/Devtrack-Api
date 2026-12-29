using System.ComponentModel.DataAnnotations;

namespace DevTrack.Api.Options
{
    /// Monitoring settings, read from the "Monitoring" configuration section.
    public class MonitoringOptions
    {
        /// Name of the configuration section.
        public const string SectionName = "Monitoring";

        /// Duration in milliseconds above which a request is considered slow.
        [Range(0, 60000)]
        public int SlowRequestThresholdMs { get; set; }
    }
}