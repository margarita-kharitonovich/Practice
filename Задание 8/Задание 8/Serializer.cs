using _8_задача;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace _8_задача
{
    public class Serializer
    {
        static public void Save(string path, Person person)
        {
            XmlSerializer xml = new XmlSerializer(typeof(Person));

            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                xml.Serialize(fs, person);
            }
        }
        static public string SerializeToString(Person p)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Person));
            using (StringWriter sw = new StringWriter())
            {
                serializer.Serialize(sw, p);
                return sw.ToString();
            }
        }
    }
}