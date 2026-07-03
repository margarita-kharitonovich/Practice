using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        public static T FindItem<T>(IEnumerable<T> collection, Predicate<T> match)
        {
            foreach (var item in collection)
            {
                if (match(item))
                {
                    return item;
                }
            }
            return default;
        }
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("ДЕМОНСТРАЦИЯ ОСНОВНОГО ЗАДАНИЯ:\n");

            Storage<Book> bookWarehouse = new Storage<Book>();
            Storage<Phone> phoneWarehouse = new Storage<Phone>();

            bookWarehouse.AddItem(new Book("Мастер и Маргарита", "М. Булгаков"));
            bookWarehouse.AddItem(new Book("Преступление и наказание", "Ф. Достоевский"));
            phoneWarehouse.AddItem(new Phone("iPhone 15", 99000));

            Console.WriteLine("Книги на первом складе:");
            foreach (var book in bookWarehouse.GetAll()) Console.WriteLine(book);

            Book foundBook = FindItem(bookWarehouse.GetAll(), b => b.Author == "М. Булгаков");
            Console.WriteLine($"\nНайдено через FindItem: {foundBook}");


            Console.WriteLine("\nДЕМОНСТРАЦИЯ ДОПОЛНИТЕЛЬНОГО ЗАДАНИЯ:\n");

            string x = "Первый", y = "Второй";
            Console.WriteLine($"До Swap: x = {x}, y = {y}");
            Swap(ref x, ref y);
            Console.WriteLine($"После Swap: x = {x}, y = {y}");

            Console.WriteLine("\nРабота с ArrayStorage<Fruit> (на базе массива):");
            ArrayStorage<Fruit> fruitArrayStorage = new ArrayStorage<Fruit>(5);
            fruitArrayStorage.Add(new Fruit("Яблоко", 1.5));
            fruitArrayStorage.Add(new Fruit("Банан", 2.0));

            Console.WriteLine($"Элемент под индексом 0: {fruitArrayStorage.Get(0)}");
            Console.WriteLine($"Элемент под индексом 1: {fruitArrayStorage.Get(1)}");

            Console.WriteLine("\nИспользование Dictionary<string, object> для хранения списков List<T> с разными типами данных:");

            Dictionary<string, object> centralRegistry = new Dictionary<string, object>();

            List<Book> allBooks = bookWarehouse.GetAll();
            List<Phone> allPhones = phoneWarehouse.GetAll();

            centralRegistry.Add("Книги", allBooks);
            centralRegistry.Add("Телефоны", allPhones);

            if (centralRegistry.ContainsKey("Телефоны"))
            {
                List<Phone> phonesFromDict = (List<Phone>)centralRegistry["Телефоны"];
                Console.WriteLine("Достали из Dictionary список телефонов:");
                foreach (var phone in phonesFromDict)
                {
                    Console.WriteLine($" - {phone.Model} за {phone.Price} руб.");
                }
            }
        }
    }
}
