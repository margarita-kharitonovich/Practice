using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Serialization;

namespace _8_задача
{
    public class Deserializer
    {
        static public Person Load(string path)
        {
            XmlSerializer xml = new XmlSerializer(typeof(Person));

            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                return (Person)xml.Deserialize(fs);
            }
        }
        static public Person DeserializeFromString(string xml)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Person));
            using (StringReader sr = new StringReader(xml))
            {
                return (Person)serializer.Deserialize(sr);
            }
        }
    }
}
