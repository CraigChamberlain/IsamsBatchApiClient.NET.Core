using Xunit;
using IsamsBatchApiClient.Core.Services;
using IsamsBatchApiClient.Core.Tests.Modules;

namespace IsamsBatchApiClient.Core.Tests.School
{

    public class GetAcademicHouses
    {
        private const string path = @"../../../Responses/Examples/School/GetAcademicHouses.xml";

        [Fact]
        public void GetAcademicHouses_ShouldNotThowException()
        {
            using var stream = System.IO.File.OpenRead(path);
            var deserialiser = Util.CreateDeserialiser();
            var active = deserialiser.DeserialiseStream(stream);
#if DEBUG
            var s = active.SchoolManager.AcademicHouses;
#endif
        }
    }

}