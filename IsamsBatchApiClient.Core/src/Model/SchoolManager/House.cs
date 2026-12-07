using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.SchoolManager
{
    /// <summary>
    /// A house.
    /// </summary>
    public class House : Entity
    {
        /// <summary>
        /// Gets or sets the auto-generated Id of the house master.
        /// </summary>
        [XmlAttribute]
        public required int HouseMasterId { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated Id of the assistant house master.
        /// </summary>
        [XmlAttribute]
        public required int AssistantHouseMasterId { get; set; }

        /// <summary>
        /// Gets or sets the user code of the house master.
        /// </summary>
        public required string HouseMaster { get; set; }

        /// <summary>
        /// Gets or sets the user code of the assistant house master.
        /// </summary>
        public required string AssistantHouseMaster { get; set; }

        /// <summary>
        /// Gets or sets the name of this house.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets a short code for this house.
        /// </summary>
        public required string Code { get; set; }

        /// <summary>
        /// Gets or sets the type of this house.
        /// </summary>
        public required string Type { get; set; }

        /// <summary>
        /// Gets or sets the genders for this house.
        /// </summary>
        public required string Sex { get; set; }

        /// <summary>
        /// Gets or sets the first line of the address.
        /// </summary>
        public required string Address1 { get; set; }

        /// <summary>
        /// Gets or sets the second line of the address.
        /// </summary>
        public required string Address2 { get; set; }

        /// <summary>
        /// Gets or sets the third line of the address.
        /// </summary>
        public required string Address3 { get; set; }

        /// <summary>
        /// Gets or sets the town where this house is located.
        /// </summary>
        public required string Town { get; set; }

        /// <summary>
        /// Gets or sets the county where this house is located.
        /// </summary>
        public required string County { get; set; }

        /// <summary>
        /// Gets or sets the country where this house is located.
        /// </summary>
        public required string Country { get; set; }

        /// <summary>
        /// Gets or sets the postcode of this house.
        /// </summary>
        public required string Postcode { get; set; }

        /// <summary>
        /// Gets or sets the telephone number for this house.
        /// </summary>
        public required string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the fax number for this house.
        /// </summary>
        public required string Fax { get; set; }

        /// <summary>
        /// Gets or sets the primary email address for this house.
        /// </summary>
        public required string PrimaryEmail { get; set; }

        /// <summary>
        /// Gets or sets the secondary email address for this house.
        /// </summary>
        public required string SecondaryEmail { get; set; }

        /// <summary>
        /// Gets or sets the website for this house.
        /// </summary>
        public required string Website { get; set; }

        /// <summary>
        /// Gets or sets House Tutor 1.
        /// </summary>
        public required string Tutor1 { get; set; }

        // TODO are these even used?

        /// <summary>
        /// Gets or sets House Tutor 2.
        /// </summary>
        public required string Tutor2 { get; set; }

        /// <summary>
        /// Gets or sets House Tutor 3.
        /// </summary>
        public required string Tutor3 { get; set; }

        /// <summary>
        /// Gets or sets House Tutor 4.
        /// </summary>
        public required string Tutor4 { get; set; }

        /// <summary>
        /// Gets or sets House Tutor 5.
        /// </summary>
        public required string Tutor5 { get; set; }

        /// <summary>
        /// Gets or sets House Tutor 6.
        /// </summary>
        public required string Tutor6 { get; set; }

        /// <summary>
        /// Gets or sets House Tutor 7.
        /// </summary>
        public required string Tutor7 { get; set; }

        /// <summary>
        /// Gets or sets House Tutor 8.
        /// </summary>
        public required string Tutor8 { get; set; }
    }
}