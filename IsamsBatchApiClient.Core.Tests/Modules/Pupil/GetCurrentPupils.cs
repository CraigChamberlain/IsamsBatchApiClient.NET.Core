using Xunit;
using IsamsBatchApiClient.Core.Services;
using IsamsBatchApiClient.Core.Tests.Modules;

namespace IsamsBatchApiClient.Core.Tests.Pupil
{

    public class GetCurrentPupils
    {
        private const string path = @"../../../Responses/Examples/Pupil/GetCurrentPupils.xml";

        [Fact]
        public void GetCurrentPupils_ShouldNotThowException()
        {
            using var stream = System.IO.File.OpenRead(path);
            var deserialiser = Util.CreateDeserialiser();
            var active = deserialiser.DeserialiseStream(stream);
#if DEBUG
            var s = active.PupilManager.CurrentPupils;
            var t = (Model.PupilManager.PupilManagerCurrentPupil)s[0];
#endif
        }
    }
}