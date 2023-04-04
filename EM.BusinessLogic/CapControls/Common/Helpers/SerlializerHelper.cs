using System;
using System.Xml.Serialization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
    public static class SerializerHelper
    {

        [Transaction]
        public static string SerializeAnObject(object AnObject)
        {
            XmlSerializer Xml_Serializer = new XmlSerializer(AnObject.GetType());
            StringWriter Writer = new StringWriter();
            Xml_Serializer.Serialize(Writer, AnObject);
            return Writer.ToString().Trim().Replace("\r\n", "").Replace("\0", "");
        }

        [Transaction]
        public static Object DeSerializeAnObject(string XmlOfAnObject, Type ObjectType)
        {
            StringReader StrReader = new StringReader(XmlOfAnObject);
            XmlSerializer Xml_Serializer = new XmlSerializer(ObjectType);
            XmlTextReader XmlReader = new XmlTextReader(StrReader);
            try
            {
                Object AnObject = Xml_Serializer.Deserialize(XmlReader);
                return AnObject;
            }
            finally
            {
                XmlReader.Close();
                StrReader.Close();
            }
        }
        
        [Transaction]
        public static T BinaryDeserialize<T>(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            using (var reader = XmlDictionaryReader.CreateBinaryReader(stream, XmlDictionaryReaderQuotas.Max))
            {
                var serializer = new DataContractSerializer(typeof(T));
                return (T)serializer.ReadObject(reader);
            }
        }
        
        [Transaction]
        public static byte[] BinarySerialize<T>(T obj)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = XmlDictionaryWriter.CreateBinaryWriter(stream))
                {
                    var serializer = new DataContractSerializer(typeof(T));
                    serializer.WriteObject(writer, obj);
                }
                
                return stream.ToArray();
            }
        }
    }
}

