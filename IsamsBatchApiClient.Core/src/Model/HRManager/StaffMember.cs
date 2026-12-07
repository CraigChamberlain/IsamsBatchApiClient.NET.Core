using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Model.HRManager
{
    public class StaffMember : Entity
    {
        /// <summary>
        /// Gets or sets the auto-generated Id of the person.
        /// </summary>
        [XmlAttribute]
        public required int PersonId { get; set; }

        /// <summary>
        /// Gets or sets the auto-generated GUID of the person.
        /// </summary>
        [XmlAttribute]
        public required string PersonGuid { get; set; }

        /// <summary>
        /// Gets or sets the previous Management Information System identity of this staff member.
        /// </summary>
        public required string PreviousMISId { get; set; }

        /// <summary>
        /// Gets or sets the school initials of this staff member.
        /// </summary>
        public required string Initials { get; set; }

        /// <summary>
        /// Gets or sets the user code of this staff member.
        /// </summary>
        public required string UserCode { get; set; }

        /// <summary>
        /// Gets or sets the username of this staff member.
        /// </summary>
        public required string UserName { get; set; }

        /// <summary>
        /// Gets or sets the title of this staff member.
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Gets or sets the forename of this staff member.
        /// </summary>
        public required string Forename { get; set; }

        /// <summary>
        /// Gets or sets the middle names of this staff member.
        /// </summary>
        public required string MiddleNames { get; set; }

        /// <summary>
        /// Gets or sets the surname of this staff member.
        /// </summary>
        public required string Surname { get; set; }

        /// <summary>
        /// Gets or sets the full name of this staff member.
        /// </summary>
        public required string FullName { get; set; }

        /// <summary>
        /// Gets or sets the initials of this staff member.
        /// </summary>
        public required string NameInitials { get; set; }

        /// <summary>
        /// Gets or sets the preferred forename of this staff member.
        /// </summary>
        public required string PreferredName { get; set; }

        /// <summary>
        /// Gets or sets the school salutation for this staff member.
        /// </summary>
        public required string Salutation { get; set; }

        /// <summary>
        /// Gets or sets the date of birth of this staff member.
        /// </summary>
        public DateTime DOB { get; set; }

        /// <summary>
        /// Gets or sets the gender of this staff member, specified as a single character string.
        /// </summary>
        public required string Gender { get; set; }

        /// <summary>
        /// Gets or sets the school email address of this staff member.
        /// </summary>
        public required string SchoolEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the school mobile number of this staff member.
        /// </summary>
        public required string SchoolMobileNumber { get; set; }

        /// <summary>
        /// Gets or sets the personal mobile number of this staff member.
        /// </summary>
        public required string PersonalMobileNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this staff member is a teaching member of staff.
        /// </summary>
        public required bool TeachingStaff { get; set; }

        /// <summary>
        /// Gets or sets the leaving date for this staff member.
        /// </summary>
        public DateTime LeavingDate { get; set; }

        /// <summary>
        /// Gets or sets a collection of school roles associated with a staff member.
        /// </summary>
        public required List<Role> Roles { get; set; }

        /// <summary>
        /// Gets or sets a collection of school divisions associated with a staff member.
        /// </summary>
        public required List<Division> Divisions { get; set; }
    }
}