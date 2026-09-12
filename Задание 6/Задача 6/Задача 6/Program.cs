using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Перевод температуры в шкалу Фаренгейта:\n");

            Console.Write("Введите температуру (°C): ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            Assembly asm = Assembly.LoadFrom("TemperatureLib.dll");

            Type type = asm.GetType("TemperatureLib.TemperatureConverter");

            object obj = Activator.CreateInstance(type);

            MethodInfo method = type.GetMethod("ToFahrenheit");

            object result = method.Invoke(obj, new object[] { celsius });

            Console.WriteLine($"Fahrenheit: {result}\n");

            Console.WriteLine("Получаем информацию о сборке:");

            //Console.Write("Введите путь к DLL: ");
            //string path = Console.ReadLine();

            string path = @"D:\Университет\3 курс\Practice\Задание 6\Задача 6\Задача 6\bin\Debug\TemperatureLib.dll";

            try
            {
                Assembly a = Assembly.LoadFrom(path);

                Type[] types = a.GetTypes();

                Console.WriteLine("ТИПЫ:");

                if (types.Length == 0)
                {
                    Console.WriteLine("В сборке нет типов.");
                    return;
                }

                foreach (Type t in types)
                {
                    Console.WriteLine($"\nКласс: {t.FullName}");

                    var methods = t.GetMethods();

                    Console.WriteLine(" Методы:");
                    if (methods.Length == 0)
                        Console.WriteLine("  нет методов");
                    else
                        foreach (var m in methods)
                            Console.WriteLine("  - " + m.Name);

                    var props = t.GetProperties();

                    Console.WriteLine(" Свойства:");
                    if (props.Length == 0)
                        Console.WriteLine("  нет свойств");
                    else
                        foreach (var p in props)
                            Console.WriteLine("  - " + p.Name);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}