using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace _8_задача
{
    [Serializable]
    [XmlRoot("Human")]
    public class Person
    {
        [XmlAttribute("Name")]
        public string Name { get; set; }

        [XmlAttribute("Age")]
        public int Age { get; set; }

        public override string ToString() => $"Имя: {Name}, Возраст: {Age}";
    }
}
