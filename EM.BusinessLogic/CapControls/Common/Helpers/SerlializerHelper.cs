using System;
using System.Xml.Serialization;
using System.IO;
using System.Xml;
using System.Runtime.Serialization.Formatters.Binary;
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

        /// <summary>
        ///  Creates a DeepClone of the passed in object.
        /// </summary>
        [Transaction]
        public static T DeepClone<T>(T obj)
        {
            using (var ms = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(ms, obj);
                ms.Position = 0;
                return (T)formatter.Deserialize(ms);
            } //using MemoryStream
        } //DeepClone
    }
}

