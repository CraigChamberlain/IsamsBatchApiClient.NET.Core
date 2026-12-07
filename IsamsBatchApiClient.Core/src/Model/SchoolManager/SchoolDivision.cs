using System.Collections.Generic;
using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.SchoolManager
{
    public class SchoolDivision : AuthoredEntity
    {
        /// <summary>
        /// Gets or sets the name of this division.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets a short code for this division.
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// Gets or sets a collection of school years associated with a school division.
        /// </summary>
        [XmlArrayItem(
            ElementName = "Year",
            IsNullable = true,
            Type = typeof(Model.SchoolManager.MinimalYear))]
        public List<MinimalYear>? Years { get; set; }
    }
}