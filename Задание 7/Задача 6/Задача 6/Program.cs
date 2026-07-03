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
            Console.WriteLine("Перевод температуры в шкалу Фаренгейта:\n");

            Console.Write("Введите температуру (°C): ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            Assembly asm = Assembly.LoadFrom("TemperatureLib.dll");

            Type type = asm.GetType("TemperatureLib.TemperatureConverter");

            object obj = Activator.CreateInstance(type);

            MethodInfo method = type.GetMethod("ToFahrenheit");

            object result = method.Invoke(obj, new object[] { celsius });

            Console.WriteLine($"Fahrenheit: {result}\n");

            Console.WriteLine("Что показать?");
            Console.WriteLine("1 - Методы");
            Console.WriteLine("2 - Свойства");
            Console.WriteLine("3 - Всё");

            string choice = Console.ReadLine();

            string path = @"D:\Университет\3 курс\Практика\Задание 7\Задача 6\Задача 6\bin\Debug\TemperatureLib.dll";

            try
            {
                Assembly a = Assembly.LoadFrom(path);

                Type[] types = a.GetTypes();

                if (types.Length == 0)
                {
                    Console.WriteLine("В сборке нет типов.");
                    return;
                }

                foreach (Type t in types)
                {
                    Console.WriteLine($"\n");
                    Console.WriteLine($"Класс: {t.FullName}");

                    Console.WriteLine("Атрибуты класса:");

                    object[] classAttributes = t.GetCustomAttributes(false);

                    if (classAttributes.Length == 0)
                        Console.WriteLine("  нет атрибутов");
                    else
                        foreach (object attr in classAttributes)
                            Console.WriteLine("  - " + attr.GetType().Name);

                    if (choice == "1" || choice == "3")
                    {
                        Console.WriteLine("\nМетоды:");

                        MethodInfo[] methods = t.GetMethods();

                        if (methods.Length == 0)
                        {
                            Console.WriteLine("  нет методов");
                        }
                        else
                        {
                            foreach (MethodInfo m in methods)
                            {
                                Console.WriteLine($"- {m.Name}");

                                object[] attrs = m.GetCustomAttributes(false);

                                if (attrs.Length == 0)
                                {
                                    Console.WriteLine("    Атрибутов нет");
                                }
                                else
                                {
                                    foreach (object attr in attrs)
                                    {
                                        Console.WriteLine("    Атрибут: " + attr.GetType().Name);
                                    }
                                }
                            }
                        }
                    }

                    if (choice == "2" || choice == "3")
                    {
                        Console.WriteLine("\nСвойства:");

                        PropertyInfo[] properties = t.GetProperties();

                        if (properties.Length == 0)
                        {
                            Console.WriteLine("  нет свойств");
                        }
                        else
                        {
                            foreach (PropertyInfo p in properties)
                            {
                                Console.WriteLine($"- {p.Name}");

                                object[] attrs = p.GetCustomAttributes(false);

                                if (attrs.Length == 0)
                                {
                                    Console.WriteLine("    Атрибутов нет");
                                }
                                else
                                {
                                    foreach (object attr in attrs)
                                    {
                                        Console.WriteLine("    Атрибут: " + attr.GetType().Name);
                                    }
                                }
                            }
                        }
                    }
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