using IsamsBatchApiClient.Core.Collections;
using System.IO;
using System.Xml.Serialization;

namespace IsamsBatchApiClient.Core.Services
{
    public class Deserialiser
    {
        private readonly XmlSerializer serialiser;

        protected Deserialiser(XmlSerializer serialiser)
        {
            this.serialiser = serialiser;
        }

        protected static Deserialiser CreateDeserialiser<T>()
        {
            var serializer = CreateXmlDeserialiser<T>();
            return new Deserialiser(serializer);
        }

        public static Deserialiser CreateDeserialiser()
        {
            return CreateDeserialiser<Isams>();
        }

        public static Deserialiser CreateDeserialiser(XmlNodeEventHandler unknownXmlNodeEventHandler, XmlAttributeEventHandler unknownXmlAttributeEventHandler)
        {
            return CreateDeserialiser<Isams>(unknownXmlNodeEventHandler, unknownXmlAttributeEventHandler);
        }

        protected static Deserialiser CreateDeserialiser<T>(XmlNodeEventHandler unknownXmlNodeEventHandler, XmlAttributeEventHandler unknownXmlAttributeEventHandler)
        {
            var serializer = CreateXmlDeserialiser<T>(unknownXmlNodeEventHandler, unknownXmlAttributeEventHandler);
            return new Deserialiser(serializer);
        }

        protected static XmlSerializer CreateXmlDeserialiser<T>()
        {
            return new XmlSerializer(typeof(T), new XmlRootAttribute("iSAMS"));
        }

        protected static XmlSerializer CreateXmlDeserialiser<T>(XmlNodeEventHandler unknownXmlNodeEventHandler, XmlAttributeEventHandler unknownXmlAttributeEventHandler)
        {
            var serializer = CreateXmlDeserialiser<T>();
            serializer.UnknownNode += unknownXmlNodeEventHandler;
            serializer.UnknownAttribute += unknownXmlAttributeEventHandler;
            return serializer;
        }

        public T? DeserialiseStream<T>(Stream stream)
        {
            return (T?)this.serialiser.Deserialize(stream);
        }

        public Isams? DeserialiseStream(Stream stream)
        {
            return this.DeserialiseStream<Isams>(stream);
        }
    }
}