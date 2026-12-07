using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.PupilManager
{
    /// <summary>
    /// A sibling of a student.
    /// </summary>
    public class Sibling : AuthoredEntityWithAuthorID
    {
        /// <summary>
        /// Gets or sets the auto-generated Id of the sibling.
        /// </summary>
        [XmlAttribute]
        public required int PupilId { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated GUID of the person.
        /// </summary>
        [XmlAttribute]
        public required string PersonGuid { get; set; }

        /// <summary>
        /// Gets or sets the status of this student at the school, such as Current, Former, etc.
        /// </summary>
        public required string Status { get; set; }

        /// <summary>
        /// Gets or sets a collection of student siblings associated with a student.
        /// </summary>
        public required string SchoolId { get; set; }
    }
}