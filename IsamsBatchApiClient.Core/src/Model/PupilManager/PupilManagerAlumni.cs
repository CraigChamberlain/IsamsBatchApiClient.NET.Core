using System;

namespace IsamsBatchApiClient.Core.Model.PupilManager
{
    /// <summary>
    /// A former student.
    /// </summary>
    public class PupilManagerAlumni : PupilManagerInitialisedPupil
    {
        /// <summary>
        /// Gets or sets the term in which this student left school.
        /// </summary>
        public required string LeavingTerm { get; set; }

        /// <summary>
        /// Gets or sets the school year in which this student left school which is a numeric value.
        /// </summary>
        public int LeavingSchoolYear { get; set; }

        /// <summary>
        /// Gets or sets the academic house of this student when they left school.
        /// </summary>
        public required string LeavingAcademicHouse { get; set; }

        /// <summary>
        /// Gets or sets the boarding house of this student when they left school.
        /// </summary>
        public required string LeavingBoardingHouse { get; set; }
    }
}