namespace DatabaseQueryWorkbench.Models
{
    /// <summary>
    /// Represents the execution status of a query.
    /// </summary>
    public enum QueryStatus
    {
        /// <summary>
        /// Query executed successfully.
        /// </summary>
        Success = 0,

        /// <summary>
        /// Query execution failed with an error.
        /// </summary>
        Error = 1,

        /// <summary>
        /// Query execution was cancelled by the user.
        /// </summary>
        Cancelled = 2
    }
}
