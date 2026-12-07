using System;

namespace IsamsBatchApiClient.Core.Model.PupilManager
{
    /// <summary>
    /// An applicant.
    /// </summary>
    public class PupilManagerApplicant : PupilManagerPupil
    {
        /// <summary>
        /// Gets or sets the current admissions status of this applicant.
        /// </summary>
        public required string AdmissionsStatus { get; set; }

        /// <summary>
        /// Gets or sets the school year in which this applicant will enrol with the school.
        /// </summary>
        public int EnrolmentSchoolYear { get; set; }

        /// <summary>
        /// Gets or sets the NC year in which this applicant will enrol with the school.
        /// </summary>
        public int EnrolmentNCYear { get; set; }

        /// <summary>
        /// Gets or sets the date when this applicant will enrol with the school.
        /// </summary>
        public DateTime EnrolmentDate { get; set; }

        /// <summary>
        /// Gets or sets the term in which this applicant will enrol with the school.
        /// </summary>
        public required string EnrolmentTerm { get; set; }

        /// <summary>
        /// Gets or sets the date when this applicant registered with the school.
        /// </summary>
        public DateTime RegisteredDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the applicant is a re-admission.
        /// </summary>
        public bool IsReAdmission { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the current school of this applicant.
        /// </summary>
        public int CurrentSchoolId { get; set; }
    }
}