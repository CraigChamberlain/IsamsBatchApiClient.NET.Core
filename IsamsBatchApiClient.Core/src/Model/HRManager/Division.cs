namespace IsamsBatchApiClient.Core.Model.HRManager
{
    /// <summary>
    /// A school division associated with a staff member.
    /// </summary>
    public class Division : Entity
    {
        /// <summary>
        /// Gets or sets the name of this school division.
        /// </summary>
        public required string Name { get; set; }
    }
}