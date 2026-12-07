using System.Collections.Generic;
using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.PupilManager
{
    /// <summary>
    /// A student.
    /// </summary>
    // TODO should not be confused with PassportPupil.  Could use a custom deserialiser?  ISAMS have made a mess of the API and it is broken.
    public class SiblingsPupil : AuthoredEntityWithAuthorID
    {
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
        public required List<Sibling> Siblings { get; set; }
    }
}