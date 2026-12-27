using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace EventDesk.Core.Data
{
    /// <summary>Turns objects into readable JSON and back, using only built-in .NET classes.</summary>
    public static class JsonFile
    {
        private static readonly DataContractJsonSerializerSettings Settings =
            new DataContractJsonSerializerSettings
            {
                DateTimeFormat = new DateTimeFormat("yyyy-MM-dd'T'HH:mm:ss")
            };

        public static byte[] Serialize<T>(T value)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = JsonReaderWriterFactory.CreateJsonWriter(stream, new UTF8Encoding(false), false, true, "  "))
                {
                    new DataContractJsonSerializer(typeof(T), Settings).WriteObject(writer, value);
                }
                return stream.ToArray();
            }
        }

        public static T Deserialize<T>(byte[] json)
        {
            using (var stream = new MemoryStream(json))
            {
                var value = (T)new DataContractJsonSerializer(typeof(T), Settings).ReadObject(stream);
                if (value == null) throw new SerializationException("The file is empty.");
                return value;
            }
        }
    }
}
