using Xunit;
using IsamsBatchApiClient.Core.Services;
using IsamsBatchApiClient.Core.Tests.Modules;

namespace IsamsBatchApiClient.Core.Tests.School
{

    public class GetPastoralTutors
    {
        private const string path = @"../../../Responses/Examples/School/GetPastoralTutors.xml";

        [Fact]
        public void GetPastoralTutors_ShouldNotThowException()
        {
            using var stream = System.IO.File.OpenRead(path);
            var deserialiser = Util.CreateDeserialiser();
            var active = deserialiser.DeserialiseStream(stream);
#if DEBUG
            var s = active.SchoolManager.PastoralTutors;
#endif
        }
    }

}