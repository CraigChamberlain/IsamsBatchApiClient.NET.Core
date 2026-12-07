using System;
using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.PupilManager
{
    /// <summary>
    /// A current student record managed through the Student Manager module.
    /// </summary>
    public class PupilManagerCurrentPupil : PupilManagerInitialisedPupil
    {
        /// <summary>
        /// Gets or sets the auto-generated Id of the associated division.
        /// </summary>
        [XmlAttribute]
        public int DivisionId { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the associated academic house.
        /// </summary>
        [XmlAttribute]
        public int AcademicHouseId { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the associated boarding house.
        /// </summary>
        [XmlAttribute]
        public int BoardingHouseId { get; set; }

        /// <summary>
        /// Gets or sets the school year in which this student was enrolled at this school which is a numeric value.
        /// </summary>
        public int EnrolmentSchoolYear { get; set; }

        /// <summary>
        /// Gets or sets the date in which this student was enrolled at this school.
        /// </summary>
        public DateTime EnrolmentDate { get; set; }

        /// <summary>
        /// Gets or sets the term in which this student was enrolled at this school.
        /// </summary>
        public required string EnrolmentTerm { get; set; }

        /// <summary>
        /// Gets or sets the academic house of this student.
        /// </summary>
        public required string AcademicHouse { get; set; }

        /// <summary>
        /// Gets or sets the boarding house of this student.
        /// </summary>
        public required string BoardingHouse { get; set; }

        /// <summary>
        /// Gets or sets the form of this student.
        /// </summary>
        public required string Form { get; set; }

        /// <summary>
        /// Gets or sets the static Id of the National Curriculum Year of this student.
        /// </summary>
        public int NCYear { get; set; }

        /// <summary>
        /// Gets or sets the first division associated with this student's National Curriculum Year.
        /// </summary>
        public required string DivisionName { get; set; }

        /// <summary>
        /// Gets or sets the personal mobile number of this student.
        /// </summary>
        public required string MobileNumber { get; set; }

        /// <summary>
        /// Gets or sets the type of student.
        /// </summary>
        public required string PupilType { get; set; }

        /// <summary>
        /// Gets or sets a comma-separated list of nationalities of the student, ordered by priority.
        /// </summary>
        public required string Nationalities { get; set; }

        /// <summary>
        /// Gets or sets a comma-separated list of languages of the student, ordered by priority.
        /// </summary>
        public required string Languages { get; set; }

        /// <summary>
        /// Gets or sets the  user code of this student's tutor.
        /// </summary>
        public required string Tutor { get; set; }
    }
}