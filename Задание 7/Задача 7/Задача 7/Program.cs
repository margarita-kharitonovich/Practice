using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Задача_7.Employees;

namespace Задача_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] employees =
            {
                new Director("Иван"),
                new Manager("Анна"),
                new Programmer("Алексей")
            };

            foreach (Employee employee in employees)
            {
                CheckAccess(employee);
                Console.WriteLine();
            }
        }
        static void CheckAccess(Employee employee)
        {
            Type type = employee.GetType();

            AccessLevelAttribute attribute = (AccessLevelAttribute)Attribute.GetCustomAttribute(type, typeof(AccessLevelAttribute));

            Console.WriteLine($"Сотрудник: {employee.Name}");
            Console.WriteLine($"Должность: {type.Name}");
            Console.WriteLine($"Уровень доступа: {attribute.Level}");

            if (attribute.Level == "High")
            {
                Console.WriteLine("Доступ в защищенную секцию разрешен.");
            }
            else
            {
                Console.WriteLine("Доступ запрещен.");
            }
        }
    }
}
