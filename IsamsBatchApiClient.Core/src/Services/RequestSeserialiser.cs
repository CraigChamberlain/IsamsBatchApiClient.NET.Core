using System.IO;
using System.Xml.Serialization;
using IsamsBatchApiClient.Core.Requests;

namespace IsamsBatchApiClient.Core.Services
{
    public class RequestSeserialiser
    {
        private readonly XmlSerializer serialiser;

        private RequestSeserialiser(XmlSerializer serialiser)
        {
            this.serialiser = serialiser;
        }

        public static RequestSeserialiser CreateSerialiser()
        {
            var serializer = new XmlSerializer(typeof(Filters));
            return new RequestSeserialiser(serializer);
        }

        public void SerialiseToStream(Stream stream, Filters filters)
        {
            this.serialiser.Serialize(stream, filters);
            stream.Position = 0;
#if DEBUG
            StreamReader sr = new (stream);
            var s = sr.ReadToEnd();
            stream.Position = 0;
#endif
        }
    }
}