namespace DevTrack.Api.Exceptions
{
    /// Domain error for a request that conflicts with the current state, such as a project code already in use.
    /// For now the controllers turn it into a 409.
    public class ConflictException : Exception
    {
        /// Creates the exception with a message the client can read.
        public ConflictException(string message) : base(message) { }
    }
}
