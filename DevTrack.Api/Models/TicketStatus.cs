namespace DevTrack.Api.Models
{
    /// Stage of a ticket in the workflow, in order.
    public enum TicketStatus
    {
        Open,
        InProgress,
        InReview,
        Closed
    }
}
