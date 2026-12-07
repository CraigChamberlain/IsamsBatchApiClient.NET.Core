using Xunit;
using System;
using IsamsBatchApiClient.Core.Services;
using IsamsBatchApiClient.Core.Tests.Modules;

namespace IsamsBatchApiClient.Core.Tests.Pupil
{

    public class GetCurrentPupilsExtraNodeAttr
    {
        private const string path = @"../../../Responses/Examples/Pupil/GetCurrentPupilsExtraAttr.xml";

        [Fact]
        public void GetCurrentPupilsExtra_ShouldThrowException()
        {
            using var stream = System.IO.File.OpenRead(path);
            var deserialiser = Util.CreateDeserialiser();
            Assert.Throws<InvalidOperationException>(() => deserialiser.DeserialiseStream(stream));
        }

        [Fact]
        public void GetCurrentPupilsExtra_ShouldNotThrowException()
        {
            using var stream = System.IO.File.OpenRead(path);
            var deserialiser = Deserialiser.CreateDeserialiser();
            var active = deserialiser.DeserialiseStream(stream);
#if DEBUG
            var s = active.PupilManager.CurrentPupils;
            var t = (Model.PupilManager.PupilManagerCurrentPupil)s[0];
#endif
        }

    }
}