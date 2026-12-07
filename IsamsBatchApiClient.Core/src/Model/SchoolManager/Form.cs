using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.SchoolManager
{
    public class Form
    {
        /// <summary>
        /// Gets or sets the auto-generated Id of the last user to update or create this record.
        /// </summary>
        [XmlAttribute]
        public required int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the name of this form.
        /// </summary>
        [XmlAttribute]
        public required string Id { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the associated staff member who is tutor of this form.
        /// </summary>
        [XmlAttribute]
        public required int TutorId { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the associated staff member who is assistant tutor of this form.
        /// </summary>
        // TODO check this ever works
        [XmlAttribute]
        public required int AssistantTutorId { get; set; }

        // TODO check docs updated?

        /// <summary>
        /// Gets or sets the Undocumented: The auto-generated Id of the associated staff member who is the 2nd assistant tutor of this form.
        /// </summary>
        [XmlAttribute]
        public required int SecondAssistantTutorId { get; set; }

        /// <summary>
        /// Gets or sets the static Id of the associated National Curriculum Year.
        /// </summary>
        [XmlAttribute]
        public required int YearId { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the associated room.
        /// </summary>
        // TODO Has Legacy Node too.
        [XmlAttribute]
        public required int RoomId { get; set; }

        /// <summary>
        /// Gets or sets the name of this form.
        /// </summary>
        [XmlElement(ElementName = "Form")]
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the user code of the associated staff member who is tutor of this form.
        /// </summary>
        [System.Obsolete("Use TutorId")]
        public required string Tutor { get; set; }

        /// <summary>
        /// Gets or sets the user code of the associated staff member who is assistant tutor of this form.
        /// </summary>
        // [System.Obsolete("Use TutorId")]
        // public string AssistantFormTutor { get; set; }

        /// <summary>
        /// Gets or sets the user code of the associated staff member who is second assistant tutor of this form.
        /// </summary>
        // [System.Obsolete("Use SecondAssistantTutorId")]
        //        public string SecondAssistantFormTutor { get; set; }

        /// <summary>
        /// Gets or sets the static Id of the associated National Curriculum Year.
        /// </summary>
        // [System.Obsolete("Use YearId")]
        // public int NationalCurriculumYear { get; set; }

        /// <summary>
        /// Gets or sets the user code of the last user to update or create this record.
        /// </summary>
        // [System.Obsolete("Use related Author Object via AuthorId")]
        // public string Author { get; set; }

        // Todo update docs and delete commented code

        /// <summary>
        /// Gets or sets the email address of this form.
        /// </summary>
        public required string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the website for this form.
        /// </summary>
        public required string Website { get; set; }

        /// <summary>
        /// Gets or sets the date and time that the record was last updated by the author.
        /// </summary>
        public System.DateTime LastUpdated { get; set; }
    }
}