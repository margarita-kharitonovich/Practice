using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Задание_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Текущая локаль:" + CultureInfo.CurrentCulture);
            Task1();
            Task2();
        }
        public static void Task1()
        {
            using (StreamWriter fs = new StreamWriter(File.Open("FileCheck.txt", FileMode.Create)))
            {
                string[] products =
                {
                    "Молоко",
                    "Хлеб",
                    "Яйца",
                    "Сыр",
                    "Яблоки",
                    "Кофе",
                    "Чай",
                    "Шоколад",
                    "Макароны",
                    "Сок"
                };

                DateTime[] purchaseDates =
                {
                    new DateTime(2026, 6, 15),
                    new DateTime(2026, 6, 16),
                    new DateTime(2026, 6, 18),
                    new DateTime(2026, 6, 20),
                    new DateTime(2026, 6, 21),
                    new DateTime(2026, 6, 23),
                    new DateTime(2026, 6, 24),
                    new DateTime(2026, 6, 26),
                    new DateTime(2026, 6, 27),
                    new DateTime(2026, 6, 29)
                };

                fs.WriteLine("Формат локали пользователя:");
                for (int i = 0; i < products.Length; i++)
                {
                    fs.WriteLine(products[i] + " - " + purchaseDates[i].ToString("d", CultureInfo.CurrentCulture));
                }

                fs.WriteLine("Формат локали en-US:");
                for (int i = 0; i < products.Length; i++)
                {
                    fs.WriteLine(products[i] + " - " + purchaseDates[i].ToString("d", new CultureInfo("en-US")));
                }
            }
        }
        public static void Task2()
        {
            string login;
            string password;
            Console.Write("Введите ваш логин: ");
            login = Console.ReadLine();
            Console.Write("Введите ваш пароль: ");
            password = Console.ReadLine();

            string loginPattern = @"^[A-Za-z]+$";
            string passwordPattern = @"^[a-zA-Z0-9\W_]+$";

            if (!Regex.IsMatch(login, loginPattern))
            {
                Console.WriteLine("Логин должен содержать только латинские буквы и не может быть пустым!");
                return;
            }

            if (!Regex.IsMatch(password, passwordPattern))
            {
                Console.WriteLine("Пароль содержит недопустимые символы или пустой!");
                return;
            }

            Console.WriteLine("Регистрация успешна!");
        }
    }
}
