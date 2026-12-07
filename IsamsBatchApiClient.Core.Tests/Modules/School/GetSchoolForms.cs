using Xunit;
using IsamsBatchApiClient.Core.Services;
using IsamsBatchApiClient.Core.Tests.Modules;

namespace IsamsBatchApiClient.Core.Tests.School
{

    public class GetSchoolForms
    {
        private const string path = @"../../../Responses/Examples/School/GetSchoolForms.xml";

        [Fact]
        public void GetSchoolForms_ShouldNotThowException()
        {
            using var stream = System.IO.File.OpenRead(path);
            var deserialiser = Util.CreateDeserialiser();
            var active = deserialiser.DeserialiseStream(stream);
#if DEBUG
            var s = active.SchoolManager.Forms;
#endif
        }
    }

}