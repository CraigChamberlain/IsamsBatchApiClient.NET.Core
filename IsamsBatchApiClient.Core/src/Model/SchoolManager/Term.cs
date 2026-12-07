using System;

namespace IsamsBatchApiClient.Core.Model.SchoolManager
{
    /// <summary>
    /// A term.
    /// </summary>
    public class Term : AuthoredEntityIdOnly
    {
        /// <summary>
        /// Gets or sets the year of this school term.
        /// </summary>
        public required int SchoolYear { get; set; }

        /// <summary>
        /// Gets or sets the name of this school term.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the start date of this school term.
        /// </summary>
        public required DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date of this school term.
        /// </summary>
        public required DateTime FinishDate { get; set; }
    }
}