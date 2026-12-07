using System;

namespace IsamsBatchApiClient.Core.Model.PupilManager
{
    /// <summary>
    /// Base Class for Alumni and Current Pupils.
    /// </summary>
    public abstract class PupilManagerInitialisedPupil : PupilManagerPupil
    {
        /// <summary>
        /// Gets or sets the email address of this student.
        /// </summary>
        public required string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the reason for leaving.
        /// </summary>
        public required string LeavingReason { get; set; }

        /// <summary>
        /// Gets or sets the date this student left school.
        /// </summary>
        public DateTime LeavingDate { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the future school.
        /// </summary>
        public int FutureSchoolId { get; set; }

        /// <summary>
        /// Gets or sets the future school type.
        /// </summary>
        public required string FutureSchoolType { get; set; }
    }
}