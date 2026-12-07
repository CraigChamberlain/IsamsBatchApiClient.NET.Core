using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Collections
{
    public class Isams
    {
        public PupilManager? PupilManager { get; set; }

        public HRManager? HRManager { get; set; }

        public SchoolManager? SchoolManager { get; set; }
    }
}