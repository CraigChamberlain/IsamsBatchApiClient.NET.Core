using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.SchoolManager
{
    /// <summary>
    /// A year.
    /// </summary>
    public class Year : AuthoredEntityIdOnly
    {
        /// <summary>
        /// Gets or sets the auto-generated Id of the associated staff member who is tutor of this year.
        /// </summary>
        [XmlAttribute]
        public required int TutorId { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the associated staff member who is assistant tutor of this year.
        /// </summary>
        [XmlAttribute]
        public required int AssistantTutorId { get; set; }

        /// <summary>
        /// Gets or sets the static Id of the associated National Curriculum Year.
        /// </summary>
        public required int NationalCurriculumYear { get; set; }

        /// <summary>
        /// Gets or sets the user code of the associated staff member who is tutor of this year.
        /// </summary>
        public required string Tutor { get; set; }

        /// <summary>
        /// Gets or sets the user code of the associated staff member who is assistant tutor of this year.
        /// </summary>
        public required string AssistantTutor { get; set; }

        /// <summary>
        /// Gets or sets the name of this year.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets a short code for this year.
        /// </summary>
        public required string Code { get; set; }

        /// <summary>
        /// Gets or sets the email address for this year.
        /// </summary>
        public required string Email { get; set; }

        /// <summary>
        /// Gets or sets the website for this year.
        /// </summary>
        public required string Website { get; set; }
    }
}