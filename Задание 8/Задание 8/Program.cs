using _8_задача;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "person.xml";

            Person p = new Person
            {
                Name = "Alex",
                Age = 20
            };

            // Сериализация
            Serializer.Save(path, p);

            Console.WriteLine("Объект сохранён в XML");

            // Десериализация
            Person loaded = Deserializer.Load(path);

            Console.WriteLine("Объект загружен:");
            Console.WriteLine($"Name: {loaded.Name}");
            Console.WriteLine($"Age: {loaded.Age}");


            // Сериализация в строку
            string xml = Serializer.SerializeToString(p);

            Console.WriteLine("XML для передачи по сети:");
            Console.WriteLine(xml);

            // Десериализация из строки
            Person restored = Deserializer.DeserializeFromString(xml);

            Console.WriteLine("\nОбъект восстановлен:");
            Console.WriteLine($"Name: {restored.Name}");
            Console.WriteLine($"Age: {restored.Age}");
        }
    }
}
