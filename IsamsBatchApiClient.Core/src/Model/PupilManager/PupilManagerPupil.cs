using System;
using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.PupilManager
{
    /// <summary>
    /// A base calss for Applicants, Alumni and Current Pupils.
    /// </summary>
    public abstract class PupilManagerPupil : Entity
    {
        /// <summary>
        /// Gets or sets the auto-generated GUID of the person.
        /// </summary>
        [XmlAttribute]
        public required string PersonGuid { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the person.
        /// </summary>
        [XmlAttribute]
        public required string PersonId { get; set; }

        /// <summary>
        /// Gets or sets the Unique Pupil Number (UPN) is a number that identifies each learner in England.
        /// </summary>
        public required string UPN { get; set; }

        /// <summary>
        /// Gets or sets the unique school identity of this student.
        /// </summary>
        public required string SchoolId { get; set; }

        /// <summary>
        /// Gets or sets the user code of this student.
        /// </summary>
        public required string UserCode { get; set; }

        /// <summary>
        /// Gets or sets the username of this student.
        /// </summary>
        public required string UserName { get; set; }

        /// <summary>
        /// Gets or sets the title of this student.
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Gets or sets the forename of this student.
        /// </summary>
        public required string Forename { get; set; }

        /// <summary>
        /// Gets or sets the surname of this student.
        /// </summary>
        public required string Surname { get; set; }

        /// <summary>
        /// Gets or sets the middle names of this student.
        /// </summary>
        public required string Middlename { get; set; }

        /// <summary>
        /// Gets or sets the initials of this student.
        /// </summary>
        public required string Initials { get; set; }

        /// <summary>
        /// Gets or sets the preferred forename of this student.
        /// </summary>
        public required string Preferredname { get; set; }

        /// <summary>
        /// Gets or sets the full name of this student.
        /// </summary>
        public required string Fullname { get; set; }

        /// <summary>
        /// Gets or sets the gender of this student.
        /// </summary>
        public required string Gender { get; set; }

        /// <summary>
        /// Gets or sets the date of birth of this student which is in DateTime format.
        /// </summary>
        public DateTime DOB { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the associated family members.
        /// </summary>
        public int FamilyId { get; set; }

        /// <summary>
        /// Gets or sets this optional field is used by some schools to specify an internal school identifier.
        /// </summary>
        public required string SchoolCode { get; set; }

        /// <summary>
        /// Gets or sets the ethnicity of this student.
        /// </summary>
        public required string Ethnicity { get; set; }
    }
}