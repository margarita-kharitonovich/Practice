using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.XPath;

namespace Задание_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1();
            Task2();
        }
        public static void Task1()
        {
            XmlWriter writer = XmlWriter.Create("TelephoneBook.xml");
            writer.WriteStartDocument();
            writer.WriteStartElement("MyContacts");

            writer.WriteStartElement("Contact");
            writer.WriteAttributeString("TelephoneNumber", "123456789");
            writer.WriteString("Alex");
            writer.WriteEndElement();

            writer.WriteStartElement("Contact");
            writer.WriteAttributeString("TelephoneNumber", "987654321");
            writer.WriteString("Maria");
            writer.WriteEndElement();

            writer.WriteEndElement();

            writer.WriteEndDocument();
            writer.Close();
        }
        public static void Task2()
        {
            XPathDocument doc = new XPathDocument("TelephoneBook.xml");
            XPathNavigator nav = doc.CreateNavigator();

            var nodes = nav.Select("/MyContacts/Contact/@TelephoneNumber");

            while (nodes.MoveNext())
            {
                Console.WriteLine(nodes.Current.Value);
            }
        }
    }
}
