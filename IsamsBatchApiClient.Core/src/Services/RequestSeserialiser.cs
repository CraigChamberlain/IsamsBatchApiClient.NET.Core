using System.IO;
using System.Xml.Serialization;
using IsamsBatchApiClient.Core.Requests;

namespace IsamsBatchApiClient.Core.Services
{
    public class RequestSeserialiser
    {
        private readonly XmlSerializer serialiser;

        protected RequestSeserialiser(XmlSerializer serialiser)
        {
            this.serialiser = serialiser;
        }

        public static RequestSeserialiser CreateSerialiser()
        {
            return CreateSerialiser<Filters>();
        }

        public static RequestSeserialiser CreateSerialiser<T>()
        {
            var serializer = new XmlSerializer(typeof(T));
            return new RequestSeserialiser(serializer);
        }

        public void SerialiseToStream<U>(Stream stream, U filters)
        {
            this.serialiser.Serialize(stream, filters);
            stream.Position = 0;
#if DEBUG
            StreamReader sr = new (stream);
            var s = sr.ReadToEnd();
            stream.Position = 0;
#endif
        }

        public void SerialiseToStream(Stream stream, Filters filters)
        {
            this.SerialiseToStream<Filters>(stream, filters);
        }
    }
}