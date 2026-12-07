namespace IsamsBatchApiClient.Core.Model.HRManager
{
    /// <summary>
    /// A school role associated with a staff member.
    /// </summary>
    public class Role : Entity
    {
        /// <summary>
        /// Gets or sets the name of this school role.
        /// </summary>
        public required string Name { get; set; }
    }
}